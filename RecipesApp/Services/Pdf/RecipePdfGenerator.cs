using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RecipesContracts.ViewModels;

namespace RecipesWebApp.Services.Pdf
{
    public static class RecipePdfGenerator
    {
        public static byte[] Generate(
            RecipeViewModel recipe,
            List<RecipeIngredientViewModel> ingredients,
            string fontPath,
            byte[]? imageBytes)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            FontManager.RegisterFont(File.OpenRead(fontPath));

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontFamily("DejaVu Sans").FontSize(12));
                    page.PageColor(Colors.White);

                    page.Header().Column(col =>
                    {
                        

                        col.Item().Text(recipe.Title)
                            .FontSize(20)
                            .SemiBold();

                        if (!string.IsNullOrWhiteSpace(recipe.CategoryName))
                            col.Item().Text($"Категория: {recipe.CategoryName}")
                                .FontSize(11)
                                .FontColor(Colors.Grey.Darken2);

                        col.Item().PaddingTop(5).Text(
                            $"Подготовка: {recipe.PrepTimeMinutes} мин | Готовка: {recipe.CookTimeMinutes} мин | Порций: {recipe.Servings}")
                            .FontSize(11)
                            .FontColor(Colors.Grey.Darken2);

                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    page.Content().PaddingTop(10).Column(col =>
                    {
                        if (imageBytes != null && imageBytes.Length > 0)
                        {
                            col.Item()
                               .Height(180)
                               .AlignCenter()
                               .Image(imageBytes)
                               .FitArea();

                            col.Item().PaddingTop(10);
                        }

                        if (!string.IsNullOrWhiteSpace(recipe.Description))
                        {
                            col.Item().Text("Описание").SemiBold().FontSize(14);
                            col.Item().Text(recipe.Description).FontSize(12);
                            col.Item().PaddingTop(10);
                        }

                        col.Item().Text("Ингредиенты").SemiBold().FontSize(14);

                        if (ingredients != null && ingredients.Any())
                        {
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(6);
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(2);
                                });

                                table.Header(h =>
                                {
                                    h.Cell().Text("Ингредиент").SemiBold();
                                    h.Cell().AlignRight().Text("Кол-во").SemiBold();
                                    h.Cell().AlignRight().Text("Ед.").SemiBold();
                                });

                                foreach (var ing in ingredients)
                                {
                                    table.Cell().Text(ing.IngredientName ?? "");
                                    table.Cell().AlignRight().Text(ing.Quantity.ToString("0.##"));
                                    table.Cell().AlignRight().Text(ing.Unit ?? "");
                                }
                            });
                        }
                        else
                        {
                            col.Item().Text("Ингредиенты не указаны.").FontColor(Colors.Grey.Darken2);
                        }

                        col.Item().PaddingTop(12);

                        col.Item().Text("Способ приготовления").SemiBold().FontSize(14);
                        col.Item().Text(string.IsNullOrWhiteSpace(recipe.Instructions) ? "Не указано." : recipe.Instructions);
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("RecipesApp • ");
                        x.Span(DateTime.Now.ToString("dd.MM.yyyy HH:mm")).FontColor(Colors.Grey.Darken2);
                    });
                });
            });

            return doc.GeneratePdf();
        }
    }
}
