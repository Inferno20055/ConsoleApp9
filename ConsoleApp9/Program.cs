using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Console;
namespace ConsoleApp9
{
    internal class Program
    {
        const uint MB_OK = 0x00000000;
        const uint MB_YESNO = 0x00000004;
        const uint MB_ICONQUESTION = 0x00000020;
        const uint MB_ICONINFORMATION = 0x00000040;
        private const uint WM_SETTEXT = 0x000C;  
        private const uint WM_CLOSE = 0x0010;
        /*[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]

        public static extern int MessageBox(
        IntPtr hWnd,           // Handle родительского окна (IntPtr.Zero - нет родителя)
        string text,           // Текст сообщения
        string caption,        // Заголовок окна
        uint type              // Тип окна (кнопки, иконки)



        );*/
        [DllImport("user32.dll")]
        public static extern bool MessageBeep(uint uType);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        static void Main(string[] args)
        {
            WriteLine("Приложение запущенно...");
            //WriteLine("Вызов MessageBOx из Windows API");
            //WriteLine("Нажмите любую кнопку для завершения...");
            /*int result1 = MessageBox(
            IntPtr.Zero,
            "Приветсвую тебя меня зовут Алексей.",
            "Информация о знакомлении",
            MB_OK | MB_ICONINFORMATION
            );
            int res2 = MessageBox(
                IntPtr.Zero,
                "Я студент приятно познокомится.",
                "Ознаменикновение",
                MB_OK | MB_ICONINFORMATION
                );*/
            /*string[] possibleTitles = { "Безымянный - Блокнот", "Безымянный" };

            IntPtr hWnd = IntPtr.Zero;

            foreach (var title in possibleTitles)
            {
                hWnd = FindWindow(null, title);
                if (hWnd != IntPtr.Zero)
                {
                    WriteLine($"Найдено окно с заголовком: {title}");
                    break;
                }
            }

            if (hWnd == IntPtr.Zero)
            {
                WriteLine("Окно Блокнота не найдено. Убедитесь, что Блокнот открыт.");
                return;
            }

            WriteLine("Выберите действие:");
            WriteLine("1. Изменить заголовок окна");
            WriteLine("2. Закрыть окно");
            Write("Введите 1 или 2: ");
            string choice = ReadLine();

            if (choice == "1")
            {
                WriteLine("Введите новый заголовок:");
                string newTitle = ReadLine();

                IntPtr ptrTitle = Marshal.StringToHGlobalUni(newTitle);
                try
                {
                    SendMessage(hWnd, WM_SETTEXT, IntPtr.Zero, ptrTitle);
                    WriteLine("Заголовок окна изменен успешно.");
                }
                finally
                {
                    Marshal.FreeHGlobal(ptrTitle);
                }
            }
            else if (choice == "2")
            {
                SendMessage(hWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                WriteLine("Отправлено сообщение о закрытии окна.");
            }
            else
            {
                WriteLine("Некорректный выбор.");
            }*/

            //zadanie 3 
            while (true) { 
            MessageBeep(1);
                Thread.Sleep(3000);
                MessageBeep(0x00000080);
                Thread.Sleep(1000);
                MessageBeep(0x00000080);
                Thread.Sleep(1000);
                MessageBeep(0x00000080);
                Thread.Sleep(100);
                MessageBeep(0x00000080);
                Thread.Sleep(10);
                MessageBeep(0x00000010);
                Thread.Sleep(1000);
            }
             
        }



    } 
}
