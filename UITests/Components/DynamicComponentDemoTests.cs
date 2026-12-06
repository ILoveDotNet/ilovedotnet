using BlazorDemoComponents;
using Microsoft.AspNetCore.Components;

namespace UITests.Components;

[ExcludeFromCodeCoverage]
public class DynamicComponentDemoTests
{
  [Theory]
  [InlineData(nameof(TextboxComponent), "text", "Text Box")]
  [InlineData(nameof(CheckboxComponent), "checkbox", "Check Box")]
  [InlineData(nameof(RadiobuttonComponent), "radio", "Radio Button")]
  public void Selection_RendersComponentWithLabel(string selection, string inputType, string label)
  {
    using var ctx = new BunitContext();
    var cut = ctx.Render<DynamicComponentDemo>();

    cut.Find("select").Change(selection);

    Assert.Single(cut.FindAll($"input[type='{inputType}']"));
    Assert.Equal(label, cut.Find("label").TextContent.Trim());
  }

  [Theory]
  [InlineData("Select")]
  [InlineData("UnknownComponent")]
  [InlineData(null)]
  public void InvalidSelection_ClearsRenderedComponent(string? selection)
  {
    using var ctx = new BunitContext();
    var cut = ctx.Render<DynamicComponentDemo>();
    cut.Find("select").Change(nameof(TextboxComponent));

    cut.InvokeAsync(() => cut.Instance.RenderComponent(new ChangeEventArgs { Value = selection }));
    cut.Render();

    Assert.Empty(cut.FindAll("input"));
  }
}
