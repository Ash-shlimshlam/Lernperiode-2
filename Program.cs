using System;
using System.IO;
using System.Text;



string[] names = { "Lilith Nakamura", "Julia Daniels" , "Hallon Plaintiffin" , "Aria Weber" , "Jennifer Miller" , "Kazuki Chiu" , "Deniz Richards" , "Jessalyn Byrne" , "Astrid Aberg" , "Anita Silva"};  
string[] overview = 
    {
"https://chief-split-0d9.notion.site/Lilith-Overview-4096a2c25cab809f90f0fc38ec0040d0?pvs=143" ,
"https://chief-split-0d9.notion.site/Julia-Overview-4136a2c25cab80a9bcedd23fdbc81e51" ,
"https://chief-split-0d9.notion.site/Hallon-Overview-41c6a2c25cab80d49d25cc88ff86c6bb" ,
"https://chief-split-0d9.notion.site/Aria-Overview-4256a2c25cab808e9277e40f5479d701" ,
"https://chief-split-0d9.notion.site/Jennifer-Overview-4256a2c25cab803e8166df2c2e2742b0" ,
"https://chief-split-0d9.notion.site/Kazuki-Overview-4256a2c25cab80aaab33c92aaa2f2661" ,
"https://chief-split-0d9.notion.site/Deniz-Overview-4256a2c25cab80bca50cf58435f6248c" ,
"https://chief-split-0d9.notion.site/Jessalyn-Overview-4256a2c25cab8018a917defc78c69ea8" ,
"https://chief-split-0d9.notion.site/Astrid-Overview-4256a2c25cab80c6aa3dfe0bf4e57df9" ,
"https://chief-split-0d9.notion.site/Anita-Overview-4256a2c25cab80b3a5a1f7b68d81d5a5"
      };

string[] Sypnosis = 
    {
"https://chief-split-0d9.notion.site/Lilith-Synopsis-4136a2c25cab80fba8e3ff527b896a7c?pvs=143",
"https://chief-split-0d9.notion.site/Julia-Synopsis-4136a2c25cab80498cf2ff506e326439" ,
"https://chief-split-0d9.notion.site/Hallon-Synopsis-41c6a2c25cab803084a6c76bfdde614d" ,
"https://chief-split-0d9.notion.site/Aria-Synopsis-4256a2c25cab80e4936dee7ac796dff7" ,
"https://chief-split-0d9.notion.site/Jennifer-Synopsis-4256a2c25cab80c8a449c94a1542f232" ,
"https://chief-split-0d9.notion.site/Kazuki-Synopsis-4256a2c25cab806488b9fb2c1865e5fc" ,
"https://chief-split-0d9.notion.site/Deniz-Synopsis-4256a2c25cab8069b55ef0be543dc5a0" ,
"https://chief-split-0d9.notion.site/Jessalyn-Synopsis-4256a2c25cab80a9a8b1f6b4c8ae3212" ,
"https://chief-split-0d9.notion.site/Astrid-Synopsis-4256a2c25cab80f1aa15d785d324ebf6" ,
"https://chief-split-0d9.notion.site/Anita-Synopsis-4256a2c25cab803db690e18d28cca496"
 };

string[] relationships =
{
    "https://chief-split-0d9.notion.site/Lilith-Relationships-4136a2c25cab800db194e58c03f239d4" ,
    "https://chief-split-0d9.notion.site/Julia-Relationship-4136a2c25cab80549b8ad16604c62a75" ,
    "https://chief-split-0d9.notion.site/Hallon-Relationships-41c6a2c25cab80d5bd17c4c2f95daef4" ,
    "https://chief-split-0d9.notion.site/Aria-Relationships-4256a2c25cab809eb984f25fcc208b86" ,
    "https://chief-split-0d9.notion.site/Jennifer-Relationships-4256a2c25cab805e8f47d773a258ea04" ,
    "https://chief-split-0d9.notion.site/Kazuki-Relationships-4256a2c25cab8025b9f5ffc9edb2a866" ,
    "https://chief-split-0d9.notion.site/Deniz-Relationships-4256a2c25cab8075bce8eceb6c7ae3bd" ,
    "https://chief-split-0d9.notion.site/Jessalyn-Relationships-4256a2c25cab80659445eb2b016780a0" ,
    "https://chief-split-0d9.notion.site/Astrid-Relationships-4256a2c25cab80a7bd04f3ffdbc518e8" ,
    "https://chief-split-0d9.notion.site/Anita-Relationships-4256a2c25cab8023b2c6cdca92d10666"
};

StringBuilder HTML = new StringBuilder();

HTML.AppendLine("<!DOCTYPE html>");
HTML.AppendLine("<html>");
HTML.AppendLine("<head>");
HTML.AppendLine("<meta charset= \"UTF-8\">");
HTML.AppendLine("<title>Character Archive</title>");

HTML.AppendLine("<style>");

HTML.AppendLine("* {box-sizing: border-box;}");

HTML.AppendLine("body {");
HTML.AppendLine("margin: 0;");
HTML.AppendLine("padding: 40px;");
HTML.AppendLine("font-family: 'Segoe UI', Arial, sans-serif;");
HTML.AppendLine("background: #ffe5ee;");
HTML.AppendLine("color: #743d5b;");
HTML.AppendLine("min-height: 100vh;");
HTML.AppendLine("}");

HTML.AppendLine(".page-header {");
HTML.AppendLine("text-align: center;");
HTML.AppendLine("margin-bottom: 45px;");
HTML.AppendLine("}");

HTML.AppendLine(".subtitle {");
HTML.AppendLine("color: #42979a;");
HTML.AppendLine("letter-spacing: 4px;");
HTML.AppendLine("font-size: 12px;");
HTML.AppendLine("font-weight: bold;");
HTML.AppendLine("}");

HTML.AppendLine(".page-header h1 {");
HTML.AppendLine("font-size: 42px;");
HTML.AppendLine("color: #b94f83;");
HTML.AppendLine("margin: 10px 0;");
HTML.AppendLine("}");

HTML.AppendLine(".description {");
HTML.AppendLine("color: #42979a;");
HTML.AppendLine("font-size: 16px;");
HTML.AppendLine("}");

HTML.AppendLine(".character-grid {");
HTML.AppendLine("display: grid;");
HTML.AppendLine("grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));");
HTML.AppendLine("gap: 25px;");
HTML.AppendLine("max-width: 1200px;");
HTML.AppendLine("margin: auto;");
HTML.AppendLine("}");

HTML.AppendLine(".character-card {");
HTML.AppendLine("background: rgba(255, 255, 255, 0.85);");
HTML.AppendLine("border: 1px solid #f5c7dd;");
HTML.AppendLine("border-radius: 20px;");
HTML.AppendLine("padding: 25px;");
HTML.AppendLine("box-shadow: 0 8px 20px rgba(196, 104, 151, 0.12);");
HTML.AppendLine("transition: transform 0.25s, box-shadow 0.25s;");
HTML.AppendLine("}");

HTML.AppendLine(".character-card:hover {");
HTML.AppendLine("transform: translateY(-6px);");
HTML.AppendLine("box-shadow: 0 12px 25px rgba(196, 104, 151, 0.22);");
HTML.AppendLine("}");

HTML.AppendLine(".card-number {");
HTML.AppendLine("font.size: 11px;");
HTML.AppendLine("letter-spacing: 2px;");
HTML.AppendLine("color: #42979a;");
HTML.AppendLine("font-weight: bold;");
HTML.AppendLine("}");

HTML.AppendLine(".character-card h2 {");
HTML.AppendLine("color: #a94c7b;");
HTML.AppendLine("font-size: 23px;");
HTML.AppendLine("margin: 12px 0 22px");
HTML.AppendLine("}");

HTML.AppendLine(".tabs {");
HTML.AppendLine("display: flex;");
HTML.AppendLine("flex-wrap: wrap;");
HTML.AppendLine("gap: 8px;");
HTML.AppendLine("}");

HTML.AppendLine(".tabs button {");
HTML.AppendLine("flex: 1 1 auto;");
HTML.AppendLine("backround: #e1f1f1;");
HTML.AppendLine("border: 1px solid #42979a;");
HTML.AppendLine("color: #367b7d;");
HTML.AppendLine("padding: 11px 12px;");
HTML.AppendLine("border-radiu: 12px;");
HTML.AppendLine("font-size: 13px;");
HTML.AppendLine("font-weight: 600;");
HTML.AppendLine("cursor: pointer;");
HTML.AppendLine("transition: background 0.2s, color 0.2s, transform 0.2s;");
HTML.AppendLine("}"); 

HTML.AppendLine("</style>");
HTML.AppendLine("</head>");
HTML.AppendLine("<body>");

for (int i = 0; i < names.Length; i++)
{
    HTML.AppendLine("<div class=\"character-card\">");

    HTML.AppendLine("<p class=\"card-number\">CHARACTER #" + (i + 1).ToString("D2") + "</p>");

    HTML.AppendLine("<h2>" + names[i] + "</h2>");
    HTML.AppendLine("<div class=\"tabs\">");

    HTML.AppendLine("<button onclick=\"showPage('" + overview[i] + "')\"> Overview</button>");

    HTML.AppendLine("<button onclick=\"showPage('" + Sypnosis[i] + "') \">Sypnosis</button>");

    HTML.AppendLine("<button onclick=\"showPage('" + relationships[i] + "')\">Relationships</button>");

    HTML.AppendLine("</div>");
    HTML.AppendLine("</div>");

    
}
HTML.AppendLine("<script>");
HTML.AppendLine("function showPage(url) {");
HTML.AppendLine("window.open(url, 'NotionPage', 'width=900, height=700');");
HTML.AppendLine("}");
HTML.AppendLine("</script>");

HTML.AppendLine("</body>");
HTML.AppendLine("</html>");

File.WriteAllText("../../../index.html", HTML.ToString());
