using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplications
{
    /*
     * Using web technology we can develop web applications.
     * Web applications are depending client server  architecture,
     * where as client server architecture is depending on protocols for the communication
     * between client and server
     * some of the protocols are:
     * 1)HTTP:HYPER TEXT TRANSFER PROTOCOL
     * 2)FTP:FILE TRANSFER PROTOCOL
     * 3)SMTP:SIMPLE MAIL TRANSFER PROTOCOL
     * 
     * HTTP:
     * IT IS ONE OF THE COMMUNICATION PROTOCOL
     * HTTP ALLOWS COMMUNICATION BETWEEN WEB BROWSER AND WEB SERVER.
     * HTTP IS ACTING AS  A MEDIATOR BETWEEN WEB BROWSER AND WEB SERVER.
     * 
     * FTP:
     * USING THIS protocol we can transfer files  from one machine to another machine
     * through network.
     * 
     * SMTP:
     * THIS PROTOCOL WE WILL USE IN MAILING APPLICATIONS,
     * 
     * SERVER SIDE TECHNOLOGIES:
     * The code which will execute with in web server can be called as server side code.
     * server side code we can implement by using server side technologies.
     * example: server side technologies : ASP,ASP.NET,JSP,PHP and so on...
     * every server side technology is depending on some web server to execute its code
     * due to that reason microsoft has introduced a web server called IIS(INTERNET INFORMATION SERVICES)
     * FOR microsoft server side technology called ASP AND ASP.NET
     * 
     * WHAT IS IIS?
     * IIS stands for Internet Information Services.
     * IIS is one of the popular web server which was introduced by microsoft.
     * ASP and ASP.Net technologiesdeveloped web applications are executing with the help
     * of  IIS web server.
     * IIS web server by default we are getting with all latest windows os.
     * 
     * ASP:
     * ASP stands for active server pages.
     * before .net under microsoft family we have one server side technology called as ASP.
     * by this we can say that ASP is a microsoft traditional server side 
     * technology.
     * using asp we can develop server side web pages.
     * extension of ASP page .asp
     * 
     * ASP.NET:
     * asp.net is a part of .net
     * .net is supporting for multiple technologies and multiple langauges .
     * ASP.net is a .net supporting web technology.
     * By using it we can develop web applications .
     * ASP.net code will execute with in the web server called IIS because it is a server side technology.
     * extension asp.net is .aspx
     * 
     * 
     * According to the web developer a web page can be divided into 2 parts.
     * 1)Design part
     * 2)Logic part.
     * 
     * 1)Design part.
     * When ever we want to defining the apperance of the web page.
     * in this part programmer will write controls related code or design code.
     * 
     * 2)logic part:
     * This part of the web page is defining  the functionality of the web page.
     * In this part programmer will write the business logic of the concern web page.
     * 
     * 
     * 
     * 
     * 
     */
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txtUsername.Text = "Welcome";
            
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "To ASP.NET";
        }
    }
}