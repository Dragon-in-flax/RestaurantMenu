using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantMenu
{
    public interface IExportStrategies_Subscriber
    {
        string Export(List<string> history, string employeeName);
    }

    // 1. Текстовая стратегия
    public class TextExportStrategy : IExportStrategies_Subscriber
    {
        public string Export(List<string> history, string employeeName)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"История уведомлений сотрудника: {employeeName}");
            sb.AppendLine("----------------------------------------");
            foreach (var msg in history)
            {
                sb.AppendLine(msg);
            }
            return sb.ToString();
        }
    }

    // 2. HTML-стратегия
    public class HtmlExportStrategy : IExportStrategies_Subscriber
    {
        public string Export(List<string> history, string employeeName)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html><head><meta charset='utf-8'></head><body>");
            sb.AppendLine($"<h2>История уведомлений: {employeeName}</h2><ul>");
            foreach (var msg in history)
                sb.AppendLine($"<li>{msg}</li>");
            sb.AppendLine("</ul></body></html>");
            return sb.ToString();
        }
    }

    // 3. JSON-стратегия
    public class JsonExportStrategy : IExportStrategies_Subscriber
    {
        public string Export(List<string> history, string employeeName)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine($"  \"employee\": \"{employeeName}\",");
            sb.AppendLine("  \"history\": [");
            for (int i = 0; i < history.Count; i++)
            {
                sb.Append($"    \"{history[i]}\"");
                if (i < history.Count - 1) sb.Append(",");
                sb.AppendLine();
            }
            sb.AppendLine("  ]");
            sb.AppendLine("}");
            return sb.ToString();
        }
    }
}
