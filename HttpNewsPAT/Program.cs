using HtmlAgilityPack;
using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using static System.Net.WebRequestMethods;

namespace HttpNewsPAT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TextWriterTraceListener fileListener = new TextWriterTraceListener("debug.log");
            Debug.Listeners.Add(fileListener);
            Debug.AutoFlush = true;

            Cookie cookie = SignIn("user", "user");
            ParsingHtml(GetContent(cookie));
            Console.Read();
        }

        public static Cookie SignIn(string Login, string Password)
        {
            string url = "http://news.permaviat.ru/ajax/login.php";
            Debug.WriteLine($"Выполняем запрос: {url}");
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            
            request.Method = "POST";
            Cookie cookie = null;
            request.ContentType = "application/x-www-form-urlencoded";
            request.CookieContainer = new CookieContainer();
            string postData = $"login={Login}&password={Password}";
            byte[] Data = Encoding.ASCII.GetBytes(postData);


            request.ContentLength = Data.Length;
            using (var stream = request.GetRequestStream())
            {
                stream.Write(Data, 0, Data.Length);
            }
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Debug.WriteLine($"Статус выполнения: {response.StatusCode}");

            string responseFromServer = new StreamReader(response.GetResponseStream()).ReadToEnd();
            Console.WriteLine(responseFromServer);
            foreach (Cookie c in response.Cookies)
            {
                if(c.Name == "token")
                {
                    Console.WriteLine($"{c.Name} = {c.Value}");
                    cookie = c;
                }
            }
            return cookie;
        }

        public static string GetContent(Cookie Token)
        {
            string url = "http://news.permaviat.ru/main";
            Debug.WriteLine($"Выполняем запрос: {url}");
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.CookieContainer = new CookieContainer();
            request.CookieContainer.Add(Token);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Debug.WriteLine($"Статус выполнения: {response.StatusCode}");

            string responseFromServer = new StreamReader(response.GetResponseStream()).ReadToEnd();
            return responseFromServer;
        }
        public static void ParsingHtml(string htmlCode)
        {
            var html = new HtmlDocument();
            html.LoadHtml(htmlCode);
            var document = html.DocumentNode;
            IEnumerable DivsNews = document.Descendants(0).Where(n => n.HasClass("news"));
            foreach(HtmlNode DivNews in DivsNews)
            {
                var src = DivNews.ChildNodes[1].GetAttributeValue("src", "none");
                var name = DivNews.ChildNodes[3].InnerText;
                var description = DivNews.ChildNodes[5].InnerText;
                Console.WriteLine(name + "\n" + "Изображение: " + src + "\n" + "Описание: " + description + "\n");
            }
        }
        public static void Log(string message)
        {

        }
    }
}
