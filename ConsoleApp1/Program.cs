using HtmlAgilityPack;
using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Xml;
using static System.Net.WebRequestMethods;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TextWriterTraceListener fileListener = new TextWriterTraceListener("debug.log");
            Debug.Listeners.Add(fileListener);
            Debug.AutoFlush = true;

            ParsingHtml(GetContent());
            Console.Read();
        }



        public static string GetContent()
        {
            string url = "https://ugokamsk.com/news";
            Debug.WriteLine($"Выполняем запрос: {url}");
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.CookieContainer = new CookieContainer();
            request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
            request.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,*/*;q=0.8";

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Debug.WriteLine($"Статус выполнения: {response.StatusCode}");

            string responseFromServer = new StreamReader(response.GetResponseStream(), Encoding.UTF8).ReadToEnd();
            return responseFromServer;
        }

        public static void ParsingHtml(string htmlCode)
        {
            var html = new HtmlDocument();
            html.LoadHtml(htmlCode);

            // Ищем все div, у которых в классе есть "leading" (это карточки новостей)
            // Если на странице /news другая верстка, можно заменить на поиск по "post_title_block"
            var blocks = html.DocumentNode.Descendants("div")
                              .Where(d => d.GetAttributeValue("class", "").Contains("leading"));

            int count = 0;
            foreach (var block in blocks)
            {
                // 1. Заголовок и ссылка
                var titleBlock = block.Descendants("div")
                                      .FirstOrDefault(d => d.GetAttributeValue("class", "").Contains("post_title_block"));

                string name = "Заголовок не найден";
                string url = "none";

                if (titleBlock != null)
                {
                    var linkNode = titleBlock.Descendants("a").FirstOrDefault();
                    if (linkNode != null)
                    {
                        name = linkNode.InnerText.Trim();
                        url = linkNode.GetAttributeValue("href", "none");
                        if (url.StartsWith("/")) url = "https://ugokamsk.com" + url;
                    }
                    else
                    {
                        // Если ссылки нет, просто берем текст
                        name = titleBlock.InnerText.Trim();
                    }
                }

                // 2. Описание (тег <p> внутри блока)
                var pNode = block.Descendants("p").FirstOrDefault();
                string desc = pNode != null ? pNode.InnerText.Trim() : "Описание не найдено";

                // 3. Картинка
                var imgDiv = block.Descendants("div")
                                  .FirstOrDefault(d => d.GetAttributeValue("class", "").Contains("item-image"));
                string imgSrc = "Картинка не найдена";

                if (imgDiv != null)
                {
                    var imgNode = imgDiv.Descendants("img").FirstOrDefault();
                    if (imgNode != null)
                    {
                        imgSrc = imgNode.GetAttributeValue("src", "none");
                        if (imgSrc.StartsWith("/")) imgSrc = "https://ugokamsk.com" + imgSrc;
                    }
                }

                // Выводим только если нашли заголовок (чтобы не спамить пустыми блоками)
                if (name != "Заголовок не найден")
                {
                    count++;
                    Console.WriteLine($"--- Новость {count} ---");
                    Console.WriteLine($"Заголовок: {name}");
                    Console.WriteLine($"Ссылка: {url}");
                    Console.WriteLine($"Описание: {desc}");
                    Console.WriteLine($"Картинка: {imgSrc}\n");
                }
            }

            if (count == 0)
            {
                Console.WriteLine("Новости не найдены. Возможно, изменилась верстка сайта.");
            }
        }
    }
}
