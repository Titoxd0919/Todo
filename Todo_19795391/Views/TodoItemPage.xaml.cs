using System.Threading.Tasks;
using Todo_19795391.Data;
using Todo_19795391.Models;

namespace Todo_19795391.Views;

[QueryProperty("Item", "Item")]
public partial class TodoItemPage : ContentPage
{
    TodoItem item;
    public TodoItem Item
    {
        get => BindingContext as TodoItem;
        set => BindingContext = value;
    }
    TodoItemDatabase database;
	public TodoItemPage(TodoItemDatabase todoItemDatabase)
	{
        InitializeComponent();
        database = todoItemDatabase;
    }

    private async Task OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Item.Name))
        {
            await DisplayAlert("Name Required", "Please enter a name for the todo item.", "Ok");
            return;
        }

        await database.SaveItemAsync(item);
        await Shell.Current.GoToAsync("..");
    }

    private async Task OnDeleteClicked(object sender, EventArgs e)
    {
        if (item.ID == 0)
            return;
        await database.DeleteItemAsync(item);
        await Shell.Current.GoToAsync("..");
    }

    private async Task OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}