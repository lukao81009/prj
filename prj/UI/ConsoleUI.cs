using prj.Models;
using prj.Services;
using prj.Validation;
using Spectre.Console;

namespace prj.UI
{
    public class ConsoleUI
    {
        private BookManager _manager;
        private AdminUI _adminPanel;

        public ConsoleUI(BookManager manager, AdminUI adminPanel)
        {
            _manager = manager;
            _adminPanel = adminPanel;
        }

        public void Run(User user)
        {
            while (true)
            {
                AnsiConsole.WriteLine();
                AnsiConsole.Write(new Rule("[yellow]Book Manager[/]"));
                AnsiConsole.MarkupLine("Logged in as [green]" + Markup.Escape(user.Username) + "[/] ([blue]" + user.Role + "[/])");

                var prompt = new SelectionPrompt<string>();
                prompt.Title("[bold]What do you want to do?[/]");
                prompt.AddChoices("Show all books", "Search for a book by title", "Show books sorted by year");

                if (user.IsAdmin())
                {
                    prompt.AddChoice("Admin panel");
                }

                prompt.AddChoice("Log out");

                string choice = AnsiConsole.Prompt(prompt);

                if (choice == "Show all books")
                {
                    ShowBooks(_manager.GetAllBooks());
                }
                else if (choice == "Search for a book by title")
                {
                    SearchBook();
                }
                else if (choice == "Show books sorted by year")
                {
                    ShowBooks(_manager.GetBooksSortedByYear());
                }
                else if (choice == "Admin panel")
                {
                    _adminPanel.Run(user);
                }
                else
                {
                    AnsiConsole.MarkupLine("[grey]Logged out.[/]");
                    return;
                }
            }
        }

        private void ShowBooks(List<Book> books)
        {
            if (books.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]The book list is empty.[/]");
                return;
            }

            Table table = new Table();
            table.Border(TableBorder.Rounded);
            table.BorderColor(Color.Grey);
            table.AddColumn("[bold]#[/]");
            table.AddColumn("[bold]Title[/]");
            table.AddColumn("[bold]Author[/]");
            table.AddColumn(new TableColumn("[bold]Year[/]").RightAligned());

            int number = 1;
            foreach (Book book in books)
            {
                table.AddRow(
                    number.ToString(),
                    "[green]" + Markup.Escape(book.Title) + "[/]",
                    Markup.Escape(book.Author),
                    book.PublicationYear.ToString());
                number++;
            }

            AnsiConsole.Write(table);
        }

        private void SearchBook()
        {
            string text = InputValidator.ReadNonEmpty("Enter title to search:");
            List<Book> results = _manager.SearchByTitle(text);

            if (results.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No book found.[/]");
            }
            else
            {
                ShowBooks(results);
            }
        }
    }
}
