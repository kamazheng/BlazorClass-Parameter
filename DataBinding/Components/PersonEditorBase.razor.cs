using Microsoft.AspNetCore.Components;
using DataBinding.Models;

namespace DataBinding.Components;

public partial class PersonEditorBase : ComponentBase
{
    [Parameter]
    public Person Person { get; set; } = default!;

    [Parameter]
    public EventCallback<Person> PersonChanged { get; set; }

    protected async Task OnValidSubmit()
    {
        if (PersonChanged.HasDelegate)
        {
            await PersonChanged.InvokeAsync(Person);
        }
    }
}