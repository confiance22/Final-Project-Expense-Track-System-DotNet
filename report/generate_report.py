import os

from reportlab.lib import colors
from reportlab.lib.enums import TA_CENTER, TA_JUSTIFY
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle, getSampleStyleSheet
from reportlab.lib.units import cm
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.platypus import (
    BaseDocTemplate,
    Frame,
    Image,
    ListFlowable,
    ListItem,
    NextPageTemplate,
    PageBreak,
    PageTemplate,
    Paragraph,
    Spacer,
    Table,
    TableStyle,
)

# ---------------------------------------------------------------------------
# Fonts: use Times New Roman files that ship with Windows so the report looks
# like a normal student document.
# ---------------------------------------------------------------------------
FONT_DIR = r"C:\Windows\Fonts"
pdfmetrics.registerFont(TTFont("Times", os.path.join(FONT_DIR, "times.ttf")))
pdfmetrics.registerFont(TTFont("Times-Bold", os.path.join(FONT_DIR, "timesbd.ttf")))
pdfmetrics.registerFont(TTFont("Times-Italic", os.path.join(FONT_DIR, "timesi.ttf")))
pdfmetrics.registerFont(TTFont("Times-BoldItalic", os.path.join(FONT_DIR, "timesbi.ttf")))
pdfmetrics.registerFontFamily(
    "Times",
    normal="Times",
    bold="Times-Bold",
    italic="Times-Italic",
    boldItalic="Times-BoldItalic",
)

# ---------------------------------------------------------------------------
# Styles
# ---------------------------------------------------------------------------
styles = getSampleStyleSheet()

title_style = ParagraphStyle(
    "CoverTitle",
    parent=styles["Title"],
    fontName="Times-Bold",
    fontSize=30,
    leading=34,
    alignment=TA_CENTER,
    spaceAfter=6,
)

subtitle_style = ParagraphStyle(
    "CoverSubtitle",
    parent=styles["Normal"],
    fontName="Times",
    fontSize=15,
    leading=20,
    alignment=TA_CENTER,
    textColor=colors.HexColor("#444444"),
    spaceAfter=24,
)

h1_style = ParagraphStyle(
    "H1",
    parent=styles["Heading1"],
    fontName="Times-Bold",
    fontSize=14,
    leading=18,
    spaceBefore=14,
    spaceAfter=6,
    textColor=colors.black,
)

body_style = ParagraphStyle(
    "Body",
    parent=styles["Normal"],
    fontName="Times",
    fontSize=11,
    leading=16,
    alignment=TA_JUSTIFY,
    spaceAfter=8,
)

bullet_style = ParagraphStyle(
    "Bullet",
    parent=body_style,
    spaceAfter=3,
    alignment=TA_JUSTIFY,
)

cell_style = ParagraphStyle(
    "Cell",
    parent=styles["Normal"],
    fontName="Times",
    fontSize=10,
    leading=13,
)

cell_header_style = ParagraphStyle(
    "CellHeader",
    parent=cell_style,
    fontName="Times-Bold",
)

# ---------------------------------------------------------------------------
# Document
# ---------------------------------------------------------------------------
OUTPUT = os.path.join(os.path.dirname(__file__), "27185 Confiance UFITAMAHORO Dotnet Final project.pdf")


def add_footer(canvas, doc):
    canvas.saveState()
    canvas.setFont("Times", 9)
    canvas.setFillColor(colors.HexColor("#666666"))
    canvas.drawString(2.2 * cm, 1.3 * cm, "Expense Track System - Final Project Report")
    canvas.drawRightString(A4[0] - 2.2 * cm, 1.3 * cm, f"Page {doc.page}")
    canvas.setStrokeColor(colors.HexColor("#cccccc"))
    canvas.line(2.2 * cm, 1.7 * cm, A4[0] - 2.2 * cm, 1.7 * cm)
    canvas.restoreState()


doc = BaseDocTemplate(
    OUTPUT,
    pagesize=A4,
    leftMargin=2.2 * cm,
    rightMargin=2.2 * cm,
    topMargin=2.0 * cm,
    bottomMargin=2.2 * cm,
    title="Expense Track System - Final Project Report",
    author="Confiance UFITAMAHORO",
)

frame = Frame(
    doc.leftMargin,
    doc.bottomMargin,
    doc.width,
    doc.height,
    id="normal",
)

cover_frame = Frame(
    doc.leftMargin,
    doc.bottomMargin,
    doc.width,
    doc.height,
    id="cover",
)

doc.addPageTemplates([
    PageTemplate(id="Cover", frames=[cover_frame]),
    PageTemplate(id="Body", frames=[frame], onPage=add_footer),
])

story = []

# ---------------------------------------------------------------------------
# Cover page
# ---------------------------------------------------------------------------
logo_path = os.path.join(os.path.dirname(__file__), "auca-logo.png")
if os.path.exists(logo_path):
    logo = Image(logo_path, width=10.0 * cm, height=10.0 * cm * 116 / 502)
    logo.hAlign = "CENTER"
    story.append(Spacer(1, 1.2 * cm))
    story.append(logo)
    story.append(Spacer(1, 1.4 * cm))

story.append(Paragraph("Expense Track System", title_style))
story.append(Paragraph("Expense Recording &amp; Management System", subtitle_style))

cover_rows = [
    ("Name", "Confiance UFITAMAHORO"),
    ("Student ID", "27185"),
    ("University", "Adventist University of Central Africa (AUCA)"),
    ("Faculty", "Information Technology"),
    ("Programme", "Software Engineering"),
    ("Course", "INSY 8411 \u2013 Dot Net"),
    ("Lecturer", "Mr. Ndagijimana Adonia"),
    ("Group", "Tuesday group D"),
    ("Academic Term", "2026, Semester 1"),
    ("Evaluation Date", "16 December 2026"),
]

cover_table = Table(
    [[Paragraph(f"<b>{label}</b>", cell_style), Paragraph(value, cell_style)] for label, value in cover_rows],
    colWidths=[5.0 * cm, 9.5 * cm],
)
cover_table.setStyle(
    TableStyle(
        [
            ("GRID", (0, 0), (-1, -1), 0.5, colors.HexColor("#999999")),
            ("BACKGROUND", (0, 0), (0, -1), colors.HexColor("#f2f2f2")),
            ("VALIGN", (0, 0), (-1, -1), "MIDDLE"),
            ("LEFTPADDING", (0, 0), (-1, -1), 8),
            ("RIGHTPADDING", (0, 0), (-1, -1), 8),
            ("TOPPADDING", (0, 0), (-1, -1), 7),
            ("BOTTOMPADDING", (0, 0), (-1, -1), 7),
        ]
    )
)

cover_wrapper = Table([[cover_table]], colWidths=[doc.width])
cover_wrapper.setStyle(TableStyle([("ALIGN", (0, 0), (-1, -1), "CENTER")]))

story.append(cover_wrapper)
story.append(NextPageTemplate("Body"))
story.append(PageBreak())

# ---------------------------------------------------------------------------
# Body
# ---------------------------------------------------------------------------
story.append(Paragraph("Final Project Report", ParagraphStyle(
    "ReportHeading", parent=h1_style, alignment=TA_CENTER, fontSize=16, spaceBefore=0, spaceAfter=14
)))


def heading(text):
    story.append(Paragraph(text, h1_style))


def body(text):
    story.append(Paragraph(text, body_style))


def bullets(items):
    story.append(
        ListFlowable(
            [ListItem(Paragraph(item, bullet_style), leftIndent=18) for item in items],
            bulletType="bullet",
            start="\u2022",
            leftIndent=16,
            bulletFontName="Times",
            bulletFontSize=11,
        )
    )
    story.append(Spacer(1, 6))


def data_table(header, rows, widths):
    table_data = [[Paragraph(c, cell_header_style) for c in header]]
    table_data += [[Paragraph(str(c), cell_style) for c in row] for row in rows]
    table = Table(table_data, colWidths=widths)
    table.setStyle(
        TableStyle(
            [
                ("GRID", (0, 0), (-1, -1), 0.5, colors.HexColor("#999999")),
                ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#e8e8e8")),
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
                ("LEFTPADDING", (0, 0), (-1, -1), 5),
                ("RIGHTPADDING", (0, 0), (-1, -1), 5),
                ("TOPPADDING", (0, 0), (-1, -1), 4),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 4),
            ]
        )
    )
    story.append(table)
    story.append(Spacer(1, 10))


# 1 -------------------------------------------------------------------------
heading("1. Introduction and problem statement")
body(
    "I developed Expense Track System as my final project for the Dot Net course. "
    "The project is a web application that helps a user record daily expenses and "
    "organise them by category."
)
body(
    "People often keep their daily spending in notebooks, phone notes or several "
    "spreadsheets. This makes it difficult to know how much was spent in total, which "
    "category uses the most money, or to find an older expense. There is also a risk "
    "of losing the records when the notebook or file is misplaced."
)
body(
    "Expense Track System brings expenses and categories into one web application. "
    "The user can add a category, record an expense under that category, review all "
    "expenses in a table, update a record when something changes, and delete a record "
    "that is no longer needed. The dashboard shows the total number of expenses, the "
    "total amount spent and the latest expenses."
)

# 2 -------------------------------------------------------------------------
heading("2. Project objectives")
body("The objectives of Expense Track System were to:")
bullets(
    [
        "Allow the user to create and manage expense categories.",
        "Allow the user to record an expense with a title, category, amount, date and optional notes.",
        "Display all expenses in a readable table, with the category name shown for each expense.",
        "Allow the user to update and delete existing expenses.",
        "Show a dashboard with summary totals and recent expenses.",
        "Validate form input and give clear success or error feedback.",
        "Demonstrate create, read, update and delete using ASP.NET Core MVC and a MySQL database.",
    ]
)

# 3 -------------------------------------------------------------------------
heading("3. Database design")
body(
    "I named the database <b>expensetracksystem</b>. I chose this name so that I could "
    "easily identify the project database in phpMyAdmin and in the application's "
    "connection settings. The project uses MySQL/MariaDB through XAMPP, and the C# "
    "application connects with ADO.NET using the MySqlConnector package."
)
body("The database has two (2) related tables:")
data_table(
    ["Table", "Primary Key", "What it stores"],
    [
        ["categories", "category_id", "The name of each expense category. The name is unique."],
        [
            "expenses",
            "expense_id",
            "The expense title, amount, date, notes and the category it belongs to.",
        ],
    ],
    [3.2 * cm, 3.4 * cm, 9.4 * cm],
)
body(
    "A primary key identifies a record inside its table. A foreign key connects that "
    "record to another table. In <b>expenses</b>, the column <b>category_id</b> is a "
    "foreign key that points to <b>categories.category_id</b>. This means one category "
    "can have many expenses, while each expense belongs to exactly one category. The "
    "database blocks the deletion of a category that is still used by an expense, which "
    "protects the data from being left without a category."
)

# 4 -------------------------------------------------------------------------
heading("4. How I built the application")
body(
    "<b>Step 1 - Set up the MVC project.</b> I created the web application in C# "
    "using ASP.NET Core MVC. The controllers receive requests, the models represent "
    "the data, and the Razor views display the pages in the browser."
)
body(
    "<b>Step 2 - Connected the application to the database.</b> I stored the database "
    "connection settings under <b>DefaultConnection</b> in appsettings.json. The "
    "<b>DbConnectionFactory</b> class reads that configuration and creates the MySQL "
    "connection. Queries use parameters for values supplied by the user, such as "
    "@title, @amount and @categoryId, so the input is not pasted into the SQL text."
)
body(
    "<b>Step 3 - Created the models.</b> The <b>Category</b> and <b>Expense</b> "
    "classes match the database columns and use data annotations such as [Required], "
    "[StringLength] and [Range] for validation. View models carry the form data, the "
    "list of records and the category dropdown options to the views."
)
body(
    "<b>Step 4 - Built the controllers and views.</b> <b>CategoryController</b> and "
    "<b>ExpenseController</b> contain the create, read, update and delete actions. The "
    "Expense page shows the form and the expense table together, and the shared layout "
    "provides the navigation menu used by every page."
)
body(
    "<b>Step 5 - Styled the pages.</b> I used Razor views with Bootstrap and a small "
    "site.css file. The layout keeps the navigation, forms, tables and dashboard cards "
    "consistent across the application."
)

# 5 -------------------------------------------------------------------------
heading("5. Main features")
body(
    "<b>Dashboard.</b> The home page shows the project name, the total number of "
    "expenses, the total amount spent, the number of categories and the latest five "
    "expenses."
)
body(
    "<b>Categories.</b> The user can add, list, edit and delete categories. A duplicate "
    "category name is rejected, and a category that is still used by an expense cannot "
    "be deleted."
)
body(
    "<b>Expenses.</b> The user can add, list, edit and delete expenses. Each row shows "
    "the title, category name, amount, date and notes, which makes the list easy to read."
)
body(
    "<b>Validation and feedback.</b> Required fields, positive amounts and maximum "
    "lengths are checked before saving. The application shows green success messages "
    "after an operation and red error messages when something goes wrong."
)

# 6 -------------------------------------------------------------------------
heading("6. Example of database-backed CRUD")
body(
    "The expense feature shows how the application works with the database from start "
    "to finish."
)
data_table(
    ["Operation", "What I will show during the demonstration"],
    [
        [
            "Create",
            "I will add an expense such as \u201cLunch\u201d with the category Food and "
            "an amount, then check that a new row appears in the expenses table in phpMyAdmin.",
        ],
        [
            "Read",
            "I will open the Expense page and show the new expense in the table together "
            "with its category name.",
        ],
        [
            "Update",
            "I will edit the amount of the expense and confirm that the change appears in "
            "the table and in the existing database row.",
        ],
        [
            "Delete",
            "I will confirm the deletion and check that the expense disappears from both "
            "the table and phpMyAdmin.",
        ],
    ],
    [2.6 * cm, 13.4 * cm],
)
body(
    "The form validates the expense before saving. If the title is empty or the amount "
    "is zero, the application displays a validation message and does not create a record."
)

# 7 -------------------------------------------------------------------------
heading("7. Running and testing the project")
body(
    "To run Expense Track System locally, I start MySQL in XAMPP, import the "
    "<b>database.sql</b> file in phpMyAdmin, open <b>ExpenseTrackSystem.sln</b> in "
    "Visual Studio, and run the project. The application opens on the home dashboard. "
    "I start Apache when I need to open phpMyAdmin."
)
data_table(
    ["Test", "Expected result"],
    [
        ["Open the home page.", "The dashboard shows the totals and the latest expenses."],
        ["Add a category.", "The category appears in the list and in phpMyAdmin."],
        ["Add the same category again.", "A duplicate-name error message is shown."],
        ["Add an expense.", "The expense appears in the list with its category name."],
        ["Edit an expense.", "The table and the database row show the new values."],
        [
            "Submit an expense with an empty title or amount of 0.",
            "A validation message is shown and no record is created.",
        ],
        ["Delete an expense.", "The expense is removed from the list and the database."],
        [
            "Try to delete a category used by an expense.",
            "A friendly message explains that the category cannot be deleted.",
        ],
    ],
    [7.0 * cm, 9.0 * cm],
)

# 8 -------------------------------------------------------------------------
heading("8. Conclusion")
body(
    "Expense Track System combines category and expense management in one ASP.NET Core "
    "MVC application. Building it helped me understand how information moves from a "
    "Razor form through a C# controller into a MySQL database, and how the application "
    "retrieves and displays the saved records. During the evaluation, I will demonstrate "
    "one full CRUD cycle on an expense and verify the changes in phpMyAdmin."
)

heading("Project materials")
bullets(
    [
        "GitHub repository: https://github.com/confiance22/Final-Project-Expense-Track-System-DotNet",
        "The source code, database.sql and README are included in the repository.",
    ]
)

# Build
doc.build(story)
print("Created:", OUTPUT)
