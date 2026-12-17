using System.Text;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

Console.Write("Введите имя: ");
string sourceFile = Console.ReadLine();

if (!File.Exists(sourceFile))
{
    Console.WriteLine("Исходный файл не найден!");
    return;
}

Console.Write("Введите новую кодировку (utf-8, windows-1251, ascii): ");
string encodingName = Console.ReadLine();

Console.Write("Введите новый разделитель ( , или | или \\t): ");
string newDelimiter = Console.ReadLine();
if (newDelimiter == "\\t") newDelimiter = "\t";

Console.Write("Введите имя нового файла: ");
string targetFile = Console.ReadLine();

try
{
    
    Encoding targetEncoding = Encoding.GetEncoding(encodingName);

    

    string[] lines = File.ReadAllLines(sourceFile, Encoding.UTF8);

    using (StreamWriter writer = new StreamWriter(targetFile, false, targetEncoding))
    {
        foreach (string line in lines)
        {
            
            string updatedLine = line.Replace(";", newDelimiter);
            writer.WriteLine(updatedLine);
        }
    }

    Console.WriteLine($"\nФайл успешно конвертирован и сохранён как {targetFile}");
}
catch (ArgumentException)
{
    Console.WriteLine("Ошибка: указана несуществующая кодировка.");
}
catch (Exception ex)
{
    Console.WriteLine($"Произошла ошибка: {ex.Message}");
}