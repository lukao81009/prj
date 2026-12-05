using prj.Models;
using prj.Services;
using prj.Storage;
using prj.Validation;
using Spectre.Console;

namespace prj.UI
{
    public class AdminUI
    {
        private BookManager _manager;
        private JsonBookStorage _storage;
        private AuthService _auth;

        public AdminUI(BookManager manager, JsonBookStorage storage, AuthService auth)
        {
            _manager = manager;
            _storage = storage;
            _auth = auth;
        }

        public void Run(User admin)
        {
            while (true)
            {
                AnsiConsole.WriteLine();
                AnsiConsole.Write(new Rule("[red]Admin panel[/]"));
                AnsiConsole.MarkupLine("Admin: [green]" + Markup.Escape(admin.Username) + "[/]");

                var prompt = new SelectionPrompt<string>();
                prompt.Title("[bold]Admin actions[/]");
                prompt.AddChoices("Add a new book", "Remove a book", "Add a new admin", "Show all users", "Back");

                string choice = AnsiConsole.Prompt(prompt);

                if (choice == "Add a new book")
                {
                    AddBook();
                }
                else if (choice == "Remove a book")
                {
                    RemoveBook();
                }
                else if (choice == "Add a new admin")
                {
                    AddAdmin();
                }
                else if (choice == "Show all users")
                {
                    ShowUsers();
                }
                else
                {
                    return;
                }
            }
        }

        private void AddBook()
        {
            string title = InputValidator.ReadNonEmpty("Title:");
            string author = InputValidator.ReadNonEmpty("Author:");
            int year = InputValidator.ReadYear("Publication year:");

            if (_manager.AddBook(new Book(title, author, year)))
            {
                _storage.Save(_manager.GetAllBooks());
                AnsiConsole.MarkupLine("[green]Book added and saved![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[red]This book already exists in the list.[/]");
            }
        }

        private void RemoveBook()
        {
            string title = InputValidator.ReadNonEmpty("Enter the exact title to remove:");

            if (!AnsiConsole.Confirm("Remove [yellow]" + Markup.Escape(title) + "[/]?"))
            {
                return;
            }

            if (_manager.RemoveBook(title))
            {
                _storage.Save(_manager.GetAllBooks());
                AnsiConsole.MarkupLine("[green]Book removed.[/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[red]No book with that title was found.[/]");
            }
        }

        private void AddAdmin()
        {
            string username = InputValidator.ReadUsername("New admin username:");

            if (_auth.UsernameExists(username))
            {
                AnsiConsole.MarkupLine("[red]This username is already taken.[/]");
                return;
            }

            string password = InputValidator.ReadNewPassword();
            _auth.Register(username, password, UserRole.Admin);
            AnsiConsole.MarkupLine("[green]Admin " + Markup.Escape(username) + " created.[/]");
        }

        private void ShowUsers()
        {
            Table table = new Table();
            table.Border(TableBorder.Rounded);
            table.BorderColor(Color.Grey);
            table.AddColumn("[bold]#[/]");
            table.AddColumn("[bold]Username[/]");
            table.AddColumn("[bold]Role[/]");

            int number = 1;
            foreach (User user in _auth.GetAllUsers())
            {
                table.AddRow(number.ToString(), Markup.Escape(user.Username), user.Role.ToString());
                number++;
            }

            AnsiConsole.Write(table);
        }
    }
}
