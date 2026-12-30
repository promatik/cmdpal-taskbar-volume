using System.Linq;
using System.Text.Json.Nodes;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace TaskbarVolumeExtension;

/// <summary>
/// The settings page, in the language of Windows. The one that comes with the toolkit has its name
/// and its button in English, whatever the language is.
/// </summary>
internal sealed partial class SettingsPage : ContentPage
{
    private readonly Settings _settings;

    public SettingsPage(Settings settings)
    {
        _settings = settings;
        Name = Strings.Settings;
        Icon = new IconInfo("\uE713");

        _settings.SettingsChanged += (_, _) => RaiseItemsChanged();
    }

    public override IContent[] GetContent() =>
        [.. _settings.ToContent().Cast<FormContent>().Select(form => new TranslatedForm(form))];

    private sealed partial class TranslatedForm : FormContent
    {
        private readonly FormContent _form;

        public TranslatedForm(FormContent form)
        {
            _form = form;

            var card = JsonNode.Parse(form.TemplateJson)!;
            card["actions"]![0]!["title"] = Strings.Save;
            TemplateJson = card.ToJsonString();
        }

        public override ICommandResult SubmitForm(string inputs, string data) => _form.SubmitForm(inputs, data);
    }
}
