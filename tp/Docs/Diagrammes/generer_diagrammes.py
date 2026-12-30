# Génère un PDF par diagramme dans le dossier PDF/.
# Prérequis : Graphviz (dot) + Microsoft Edge.   Lancer :  python generer_diagrammes.py
import html, re, subprocess, pathlib

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE / "PDF"
EDGE = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
FONT = "Arial"
INK = "#000000"
e = html.escape


# ------------------------------------------------------------------ classes (Graphviz)
def cls(name, attrs=(), ops=(), stereo=None):
    head = f'<FONT POINT-SIZE="9">«{e(stereo)}»</FONT><BR/>' if stereo else ""
    title = f"<I><B>{e(name)}</B></I>" if stereo == "interface" else f"<B>{e(name)}</B>"
    br = '<BR ALIGN="LEFT"/>'
    a = br.join(e(x) for x in attrs) + (br if attrs else " ")
    o = br.join(e(x) for x in ops) + (br if ops else " ")
    rows = f'<TR><TD CELLPADDING="5">{head}{title}</TD></TR>'
    rows += f'<TR><TD ALIGN="LEFT" BALIGN="LEFT" CELLPADDING="5">{a}</TD></TR>'
    if stereo != "enumeration":
        rows += f'<TR><TD ALIGN="LEFT" BALIGN="LEFT" CELLPADDING="5">{o}</TD></TR>'
    return f'<<TABLE BORDER="1" CELLBORDER="1" CELLSPACING="0" BGCOLOR="#FFFFFF" COLOR="{INK}">{rows}</TABLE>>'


def node(n, label):
    return f'  "{n}" [label={label}];\n'


def note(n, text):
    return f'  "{n}" [shape=note style=filled fillcolor="#FFFFFF" color="{INK}" fontsize=10 label="{text}"];\n'


ARROWS = {
    "compose": "arrowtail=diamond dir=back arrowhead=none",
    "aggreg": "arrowtail=odiamond dir=back arrowhead=none",
    "assoc": "arrowhead=vee",
    "depend": "arrowhead=vee style=dashed",
    "anchor": "arrowhead=none style=dashed",
}


def edge(a, b, kind, ta="", hb="", label=""):
    extra = ""
    if ta: extra += f' taillabel="{ta}"'
    if hb: extra += f' headlabel="{hb}"'
    if label: extra += f' label=" {label} "'
    return f'  "{a}" -> "{b}" [{ARROWS[kind]}{extra}];\n'


def realize(iface, impl):
    return f'  "{iface}" -> "{impl}" [arrowtail=onormal dir=back arrowhead=none style=dashed];\n'


def frame_svg(svg, tag):
    """Ajoute le cadre UML (onglet en haut à gauche) autour d'un SVG Graphviz."""
    m = re.search(r'viewBox="([\d.\-]+) ([\d.\-]+) ([\d.]+) ([\d.]+)"', svg)
    w, h = float(m.group(3)), float(m.group(4))
    pad, tab_h = 14, 22
    tab_w = 7 * len(tag) + 26
    W, H = w + 2 * pad, h + 2 * pad + tab_h
    inner = svg[svg.index(">", svg.index("<svg")) + 1: svg.rindex("</svg>")]
    return (f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}" font-family="{FONT}">'
            f'<rect x="1" y="1" width="{W-2}" height="{H-2}" fill="#FFFFFF" stroke="{INK}"/>'
            f'<path d="M1,1 h{tab_w} v{tab_h-8} l-8,8 h-{tab_w-8} z" fill="#FFFFFF" stroke="{INK}"/>'
            f'<text x="8" y="16" font-size="12">{e(tag)}</text>'
            f'<g transform="translate({pad},{pad + tab_h})"><svg width="{w}" height="{h}" viewBox="{m.group(1)} {m.group(2)} {w} {h}">{inner}</svg></g></svg>')


def dot(name, body, tag, opts=""):
    src = (f'digraph G {{\n  rankdir=TB; splines=polyline; nodesep=0.6; ranksep=0.75; {opts}\n'
           f'  node [shape=plaintext fontname="{FONT}" fontsize=10];\n'
           f'  edge [fontname="{FONT}" fontsize=9 color="{INK}" labeldistance=1.8 labelangle=25 arrowsize=0.8];\n'
           f'{body}}}\n')
    (HERE / f"{name}.dot").write_text(src, encoding="utf-8")
    svg = subprocess.run(["dot", "-Tsvg"], input=src.encode("utf-8"), capture_output=True, check=True).stdout.decode("utf-8")
    return frame_svg(svg[svg.index("<svg"):], tag)


def class_domain():
    b = node("Movie", cls("Movie", ["- Id : int", "- Title : string", "- ReleaseDate : DateTime", "- Genre : string",
                                    "- Price : decimal", "- Rating : string", "- ImageUrl : string"]))
    b += node("Order", cls("Order", ["- Id : int", "- Number : string", "- CustomerName : string", "- CustomerEmail : string",
                                    "- CreatedAt : DateTime", "- Status : OrderStatus", "- Total : decimal"],
                           ["+ Create(customer, cart) : Order", "+ Confirm()", "+ Ship()", "+ Deliver()", "+ Cancel()",
                            "- MoveTo(target, allowedFrom)"]))
    b += node("OrderLine", cls("OrderLine", ["- Id : int", "- MovieId : int", "- Title : string", "- UnitPrice : decimal",
                                            "- Quantity : int"], ["+ LineTotal() : decimal"]))
    b += node("OrderStatus", cls("OrderStatus", ["Creee", "Confirmee", "Expediee", "Livree", "Annulee"], [], "enumeration"))
    b += node("Customer", cls("Customer", ["- FullName : string", "- Email : string"]))
    b += node("CartItem", cls("CartItem", ["- MovieId : int", "- Title : string", "- Price : decimal", "- ImageUrl : string",
                                          "- Quantity : int"], ["+ Total() : decimal"]))
    b += note("n1", "Panier conservé dans le cookie\\nRpMovie.Cart (30 jours)")
    b += '  {rank=same; Order; OrderStatus;}\n  {rank=same; OrderLine; Customer; CartItem; n1;}\n'
    b += edge("Order", "OrderLine", "compose", "1", "1..*", "contient")
    b += edge("Order", "OrderStatus", "assoc", "", "1")
    b += edge("Order", "Customer", "depend", label="«use»")
    b += edge("Order", "CartItem", "depend", label="créée à partir de")
    b += edge("OrderLine", "Movie", "assoc", "*", "1")
    b += edge("CartItem", "Movie", "assoc", "*", "1")
    b += '  "CartItem" -> "n1" [arrowhead=none style=dashed constraint=false];\n'
    return dot("classes_domaine", b, "cd Domaine")


def class_design():
    b = node("IndexModel", cls("IndexModel", ["- _context : tpContext", "+ LatestMovies : List<Movie>", "+ Movies : List<Movie>"],
                               ["+ OnGetAsync()", "+ OnPostAddToCartAsync(id)"]))
    b += node("CartModel", cls("Cart.IndexModel", ["- _context : tpContext", "+ Items : List<CartItem>"],
                               ["+ OnGetAsync()", "+ OnPostIncrease(id)", "+ OnPostDecrease(id)", "+ OnPostRemove(id)",
                                "+ OnPostClear()"]))
    b += node("CheckoutModel", cls("Checkout.IndexModel", ["- _context : tpContext", "+ Customer : Customer",
                                                           "+ Items : List<CartItem>"],
                                   ["+ OnGetAsync()", "+ OnPostAsync()"]))
    b += node("OrdersModel", cls("Admin.OrdersModel", ["+ Orders : List<Order>"],
                                 ["+ OnPostShipAsync(id)", "+ OnPostDeliverAsync(id)", "+ OnPostCancelAsync(id)"]))
    b += node("CartService", cls("CartService", ["- CartCookie : string = \"RpMovie.Cart\"", "+ MaxQuantity : int = 99"],
                                 ["+ GetCartAsync(http, context) : List<CartItem>", "+ Add(http, movieId)",
                                  "+ Increase(http, movieId)", "+ Decrease(http, movieId)", "+ Remove(http, movieId)",
                                  "+ Clear(http)", "+ Count(http) : int", "- GetLines(http) : Dictionary<int,int>",
                                  "- SaveLines(http, lines)"], "static"))
    b += node("OrderService", cls("OrderService", ["- _context : tpContext"],
                                  ["+ PlaceOrderAsync(customer, cart) : Order", "+ GetAllAsync() : List<Order>",
                                   "+ ChangeStatusAsync(id, transition)"]))
    b += node("EmailService", cls("EmailService", [], ["+ SendOrderEmailsAsync(order)", "- SendAsync(to, subject, body)"]))
    b += node("tpContext", cls("tpContext", ["+ Movie : DbSet<Movie>", "+ Orders : DbSet<Order>", "+ OrderLines : DbSet<OrderLine>"]))
    b += node("Order", cls("Order", ["- Status : OrderStatus"], ["+ Create(customer, cart) : Order", "+ Confirm()", "+ Ship()",
                                                                 "+ Deliver()", "+ Cancel()"]))
    b += '  {rank=same; IndexModel; CartModel; CheckoutModel; OrdersModel;}\n'
    b += '  {rank=same; CartService; EmailService; OrderService;}\n'
    b += '  {rank=same; tpContext; Order;}\n'
    b += edge("IndexModel", "CartService", "depend")
    b += edge("CartModel", "CartService", "depend")
    b += edge("CheckoutModel", "CartService", "depend")
    b += edge("CheckoutModel", "EmailService", "assoc")
    b += edge("CheckoutModel", "OrderService", "assoc")
    b += edge("OrdersModel", "OrderService", "assoc")
    b += edge("CartService", "tpContext", "depend")
    b += edge("OrderService", "tpContext", "assoc")
    b += edge("OrderService", "Order", "depend", label="«create»")
    return dot("classes_conception", b, "cd Conception", "nodesep=0.5;")


def state_diagram():
    src = f'''digraph S {{
  rankdir=LR; nodesep=0.7; ranksep=1.0;
  node [fontname="{FONT}" fontsize=11 shape=box style="rounded,filled" fillcolor="#FFFFFF" color="{INK}" margin="0.25,0.12"];
  edge [fontname="{FONT}" fontsize=9 color="{INK}" arrowhead=vee arrowsize=0.8];
  init [shape=circle style=filled fillcolor=black label="" width=0.2];
  fin  [shape=doublecircle style=filled fillcolor=black label="" width=0.12];
  Creee [label="Créée"];
  Confirmee [label="Confirmée\\n\\nentry / envoyer emails"];
  Expediee [label="Expédiée"];
  Livree [label="Livrée"];
  Annulee [label="Annulée"];
  init -> Creee [label="valider panier [panier non vide]\\n/ Order.Create(client, panier)"];
  Creee -> Confirmee [label="Confirm()"];
  Confirmee -> Expediee [label="Ship()"];
  Expediee -> Livree [label="Deliver()"];
  Creee -> Annulee [label="Cancel()"];
  Confirmee -> Annulee [label="Cancel()"];
  Livree -> fin; Annulee -> fin;
}}'''
    (HERE / "etat_commande.dot").write_text(src, encoding="utf-8")
    svg = subprocess.run(["dot", "-Tsvg"], input=src.encode(), capture_output=True, check=True).stdout.decode("utf-8")
    return frame_svg(svg[svg.index("<svg"):], "stm Order")


# ------------------------------------------------------------------ séquences (SVG)
class Seq:
    COLW, TOP, STEP, LEFT = 190, 44, 36, 110

    def __init__(self, participants, colw=None):
        if colw: self.COLW = colw
        self.p = participants
        self.label = {pid: lab for pid, lab, _ in participants}
        self.x = {pid: self.LEFT + i * self.COLW for i, (pid, _, _) in enumerate(participants)}
        self.items, self.bars, self.frames = [], [], []
        self.y = self.TOP + 78
        self.start = {pid: self.TOP for pid, _, _ in participants}
        self.act = {pid: [] for pid, _, _ in participants}

    def box_w(self, pid):
        return max(110, 7.2 * len(self.label[pid]) + 20)

    def msg(self, a, b, text, kind="call"):
        self.items.append(("msg", a, b, text, kind, self.y))
        if kind == "call" and a != b:
            self.act[b].append(self.y)
        if kind == "return" and self.act[a]:
            y0 = self.act[a].pop()
            self.bars.append((a, y0, self.y, len(self.act[a])))
        self.y += self.STEP if a != b else self.STEP + 14

    def create(self, a, b, text):
        self.start[b] = self.y - 17
        self.items.append(("msg", a, b, text, "create", self.y))
        self.y += self.STEP + 24

    def note(self, pid, text, width=180):
        lines = text.split("\n")
        h = 15 * len(lines) + 10
        self.items.append(("note", pid, lines, width, h, self.y))
        self.y += h + 20

    def frame(self, kind, guard, a, b, body):
        y0 = self.y
        self.y += 40
        body()
        self.frames.append((kind, guard, a, b, y0, self.y))
        self.y += 16

    def svg(self, tag):
        for pid in self.act:
            while self.act[pid]:
                y0 = self.act[pid].pop()
                self.bars.append((pid, y0, self.y, len(self.act[pid])))
        H = self.y + 30
        W = self.x[self.p[-1][0]] + self.box_w(self.p[-1][0]) / 2 + 120
        o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}" font-family="{FONT}" font-size="11.5">',
             '',
             f'<defs><marker id="full" markerWidth="10" markerHeight="8" refX="9" refY="4" orient="auto"><path d="M0,0 L10,4 L0,8 z" fill="{INK}"/></marker>'
             f'<marker id="open" markerWidth="10" markerHeight="8" refX="9" refY="4" orient="auto"><path d="M0,0 L10,4 L0,8" fill="none" stroke="{INK}"/></marker></defs>',
             f'<rect x="1" y="1" width="{W-2}" height="{H-2}" fill="#fff" stroke="{INK}"/>']
        tw = 7 * len(tag) + 26
        o.append(f'<path d="M1,1 h{tw} v14 l-8,8 h-{tw-8} z" fill="#fff" stroke="{INK}"/><text x="8" y="16" font-size="12">{e(tag)}</text>')
        for kind, guard, a, b, y0, y1 in self.frames:
            x0 = min(self.x[a], self.x[b]) - 70
            x1 = max(self.x[a], self.x[b]) + 70
            o.append(f'<rect x="{x0}" y="{y0}" width="{x1-x0}" height="{y1-y0}" fill="none" stroke="{INK}"/>')
            o.append(f'<path d="M{x0},{y0} h40 v12 l-7,7 h-33 z" fill="#fff" stroke="{INK}"/>')
            o.append(f'<text x="{x0+6}" y="{y0+14}" font-weight="bold">{e(kind)}</text>')
            o.append(f'<text x="{x0+48}" y="{y0+14}" class="t">[{e(guard)}]</text>')
        for pid, label, kind in self.p:
            x, y0 = self.x[pid], self.start[pid]
            o.append(f'<line x1="{x}" y1="{y0+34}" x2="{x}" y2="{H-14}" stroke="{INK}" stroke-dasharray="5,4"/>')
            if kind == "actor":
                o.append(f'<circle cx="{x}" cy="{y0+2}" r="7" fill="#fff" stroke="{INK}"/>'
                         f'<line x1="{x}" y1="{y0+9}" x2="{x}" y2="{y0+22}" stroke="{INK}"/>'
                         f'<line x1="{x-9}" y1="{y0+13}" x2="{x+9}" y2="{y0+13}" stroke="{INK}"/>'
                         f'<line x1="{x}" y1="{y0+22}" x2="{x-7}" y2="{y0+31}" stroke="{INK}"/>'
                         f'<line x1="{x}" y1="{y0+22}" x2="{x+7}" y2="{y0+31}" stroke="{INK}"/>'
                         f'<rect x="{x-30}" y="{y0+34}" width="60" height="16" fill="#fff"/>'
                         f'<text x="{x}" y="{y0+46}" text-anchor="middle">{e(label)}</text>')
            else:
                w = self.box_w(pid)
                o.append(f'<rect x="{x-w/2}" y="{y0}" width="{w}" height="34" fill="#fff" stroke="{INK}"/>'
                         f'<text x="{x}" y="{y0+21}" text-anchor="middle" text-decoration="underline">{e(label)}</text>')
        for pid, y0, y1, depth in self.bars:
            o.append(f'<rect x="{self.x[pid]-5+depth*5}" y="{y0}" width="10" height="{max(8, y1-y0)}" fill="#fff" stroke="{INK}"/>')
        for it in self.items:
            if it[0] == "note":
                _, pid, lines, w, h, y = it
                x = self.x[pid] + 16
                o.append(f'<path d="M{x},{y} h{w-10} l10,10 v{h-10} h-{w} z M{x+w-10},{y} v10 h10" fill="#fff" stroke="{INK}"/>')
                for i, line in enumerate(lines):
                    o.append(f'<text x="{x+7}" y="{y+17+i*15}" font-size="10.5">{e(line)}</text>')
                continue
            _, a, b, text, kind, y = it
            xa, xb = self.x[a], self.x[b]
            if a == b:
                o.append(f'<path d="M{xa+5},{y} h32 v14 h-27" fill="none" stroke="{INK}" marker-end="url(#full)"/>')
                o.append(f'<text x="{xa+42}" y="{y+4}" class="t">{e(text)}</text>')
                continue
            d = 1 if xb > xa else -1
            x1 = xa + 5 * d
            x2 = xb - (self.box_w(b) / 2 + 1 if kind == "create" else 5) * d
            dash = ' stroke-dasharray="6,4"' if kind in ("return", "create") else ""
            mk = "open" if kind in ("return", "create") else "full"
            o.append(f'<line x1="{x1}" y1="{y}" x2="{x2}" y2="{y}" stroke="{INK}"{dash} marker-end="url(#{mk})"/>')
            if text:
                o.append(f'<text x="{(x1+x2)/2}" y="{y-6}" text-anchor="middle" class="t">{e(text)}</text>')
        o.append("</svg>")
        return "\n".join(o)


def seq_add_to_cart():
    s = Seq([("U", "Client", "actor"), ("C", ":IndexModel", "o"), ("DB", ":tpContext", "o"),
             ("S", "CartService", "o"), ("H", ":HttpContext", "o")])
    s.msg("U", "C", "ajouter au panier(id)")
    s.msg("C", "DB", "Movie.FindAsync(id)")
    s.msg("DB", "C", "movie", "return")

    def ok():
        s.msg("C", "S", "Add(HttpContext, id)")
        s.msg("S", "H", "Request.Cookies[\"RpMovie.Cart\"]")
        s.msg("H", "S", "json", "return")
        s.msg("S", "S", "GetLines()")
        s.msg("S", "S", "lines[id]++")
        s.msg("S", "H", "Response.Cookies.Append(json, 30 jours)")
        s.msg("H", "S", "", "return")
        s.msg("S", "C", "", "return")
        s.msg("C", "U", "page d'accueil + message", "return")
    s.frame("opt", "movie != null", "U", "H", ok)
    return s.svg("sd Ajouter au panier")


def seq_reopen():
    s = Seq([("U", "Client", "actor"), ("B", ":Navigateur", "o"), ("Cart", ":Cart.IndexModel", "o"), ("S", "CartService", "o"),
             ("DB", ":tpContext", "o")])
    s.note("B", "le cookie reste sur le disque\npendant 30 jours", 190)
    s.msg("U", "B", "ouvrir /Cart")
    s.msg("B", "Cart", "GET /Cart (cookie RpMovie.Cart)")
    s.msg("Cart", "S", "GetCartAsync(HttpContext, context)")
    s.msg("S", "S", "GetLines()")
    s.msg("S", "DB", "Movie.Where(id in ids)")
    s.msg("DB", "S", "movies", "return")
    s.msg("S", "Cart", "items", "return")
    s.msg("Cart", "B", "page panier", "return")
    s.msg("B", "U", "afficher panier", "return")
    return s.svg("sd Retrouver le panier")


def seq_checkout():
    s = Seq([("U", "Client", "actor"), ("C", ":Checkout.IndexModel", "o"), ("S", "CartService", "o"),
             ("O", ":OrderService", "o"), ("ORD", "order:Order", "o"), ("DB", ":tpContext", "o"), ("E", ":EmailService", "o")], 215)
    s.msg("U", "C", "valider(nom, email)")
    s.msg("C", "S", "GetCartAsync(HttpContext, context)")
    s.msg("S", "C", "items", "return")

    def ok():
        s.msg("C", "O", "PlaceOrderAsync(customer, items)")
        s.create("O", "ORD", "Create(customer, items)")
        s.msg("O", "DB", "Orders.Add(order)")
        s.msg("DB", "O", "", "return")
        s.msg("O", "DB", "SaveChangesAsync()")
        s.msg("DB", "O", "", "return")
        s.msg("O", "ORD", "Confirm()")
        s.msg("ORD", "O", "", "return")
        s.msg("O", "DB", "SaveChangesAsync()")
        s.msg("DB", "O", "", "return")
        s.msg("O", "C", "order", "return")
        s.msg("C", "E", "SendOrderEmailsAsync(order)")
        s.msg("E", "C", "", "return")
        s.msg("C", "S", "Clear(HttpContext)")
        s.msg("S", "C", "", "return")
        s.msg("C", "U", "page de confirmation", "return")
    s.frame("opt", "panier non vide et formulaire valide", "U", "E", ok)
    return s.svg("sd Valider la commande")


# ------------------------------------------------------------------ un PDF par diagramme
def to_pdf(name, svg):
    w = float(re.search(r'width="([\d.]+)', svg).group(1))
    h = float(re.search(r'height="([\d.]+)', svg).group(1))
    m = 30
    page = (f"<!DOCTYPE html><html><head><meta charset='utf-8'><style>@page{{size:{w+2*m:.0f}px {h+2*m+4:.0f}px;margin:0}}"
            f"body{{margin:0}}div{{padding:{m}px}}svg{{display:block}}</style></head><body><div>{svg}</div></body></html>")
    tmp = OUT / f"{name}.html"
    tmp.write_text(page, encoding="utf-8")
    pdf = OUT / f"{name}.pdf"
    subprocess.run([EDGE, "--headless=new", "--disable-gpu", "--no-pdf-header-footer", f"--print-to-pdf={pdf}", tmp.as_uri()],
                   check=True, capture_output=True, timeout=120)
    tmp.unlink()
    print("ok", pdf.name)


def main():
    OUT.mkdir(exist_ok=True)
    for old in OUT.glob("*.pdf"):
        old.unlink()
    to_pdf("1_Diagramme_de_classes_domaine", class_domain())
    to_pdf("2_Diagramme_de_classes_conception", class_design())
    to_pdf("3_Sequence_ajouter_au_panier", seq_add_to_cart())
    to_pdf("4_Sequence_retrouver_le_panier", seq_reopen())
    to_pdf("5_Sequence_valider_la_commande", seq_checkout())
    to_pdf("6_Diagramme_etat_commande", state_diagram())


if __name__ == "__main__":
    main()
