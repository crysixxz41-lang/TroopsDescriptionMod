using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.UIExtenderEx.Attributes;
using TaleWorlds.Localization;
using TaleWorlds.Library;
using TaleWorlds.CampaignSystem;
using Bannerlord.UIExtenderEx.ViewModels;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core.ViewModelCollection.Information;
using System.Threading;
using System.Xml.Linq;
using System.IO;


using TaleWorlds.InputSystem;
using System.Windows; 

namespace TroopsDescriptionMod
{
    [ViewModelMixin("RefreshValues")]
    internal class EncyclopediaHeroPageVMMixin : BaseViewModelMixin<EncyclopediaUnitPageVM>
    {
        private readonly EncyclopediaUnitPageVM _pageVM;
        private bool _exampleSpriteVisible;
        private HintViewModel _exampleSpriteHint;


        public EncyclopediaHeroPageVMMixin(EncyclopediaUnitPageVM vm) : base(vm)
        {
            _pageVM = vm;
            ExampleSpriteVisible = false;
            TroopsDescriptionSpriteHint = new HintViewModel();

        }

        private void OpenTroopDescriptionEditor(CharacterObject character)
        {
            string troopId = character.StringId;

            string existingText = TroopDescriptionStrings.GetDescriptionForTroop(troopId) ?? "";


            InformationManager.ShowTextInquiry(
                new TextInquiryData(
                    "Edit Troop Description",
                    "Enter the description for this troop.\nUse ';' for new lines.",
                    true,
                    true,
                    "Save",
                    "Cancel",
                    (input) =>
                    {
                        if (!string.IsNullOrWhiteSpace(input))
                        {
                            SaveOrUpdateTroopDescription(character, input);
                        }
                    },
                    () => { },
                    false,
                    null,
                    "",
                    existingText
                ),
                false,
                false
            );
        }

        public override void OnRefresh()
        {
            if (_pageVM.Obj == null) return;

            var character = _pageVM.Obj as CharacterObject;
            if (character == null) return;

            ExampleSpriteVisible = true;

         
            string description = TroopDescriptionStrings.GetDescriptionForTroop(character.StringId);
            if (string.IsNullOrEmpty(description))
            {
                description = "Empty description";
            }
             
            if (!string.IsNullOrEmpty(description))
                description = description.Replace(";", "\n");


            
            if (Input.IsKeyDown(InputKey.LeftControl) &&
                 Input.IsKeyDown(InputKey.E))
            {
                OpenTroopDescriptionEditor(character);
            }


             if (Input.IsKeyDown(InputKey.LeftControl) && Input.IsKeyDown(InputKey.C))
            {
                CopyToClipboardSafe(character.StringId);
              
                InformationManager.DisplayMessage(
             new InformationMessage("Troop ID copied to clipboard" + " (" + character.StringId + ")"));
            }



           
            if (Input.IsKeyDown(InputKey.LeftShift))
            {
              
                InformationManager.DisplayMessage(
             new InformationMessage($"Troop ID: {character.StringId}"));
             
            }

            TroopsDescriptionSpriteHint = new HintViewModel(new TextObject(description), null);
        }

        private void SaveOrUpdateTroopDescription(CharacterObject troop, string newText)
        {
            try
            {
                string modFolder = Path.Combine(BasePath.Name, "Modules", "TroopsDescriptionMod", "ModuleData");
                string xmlPath = Path.Combine(modFolder, "troops_description_mod_strings.xml");

                if (!File.Exists(xmlPath))
                {
                    Debug.Print("XML file not found, cannot save.");
                    return;
                }

                XDocument doc = XDocument.Load(xmlPath);

                string key = $"troopsdescriptionmod.{troop.StringId}_description";

                var existing = doc.Descendants("string")
                    .FirstOrDefault(x => x.Attribute("id")?.Value == key);

                if (existing != null)
                {
                    existing.SetAttributeValue("text", newText);
                }
                else
                {
                    doc.Root.Add(new XElement("string",
                        new XAttribute("id", key),
                        new XAttribute("text", newText)
                    ));
                }

                doc.Save(xmlPath);

                
                TroopDescriptionStrings.Load(xmlPath);

                InformationManager.DisplayMessage(
                    new InformationMessage("Description for " + troop.Name + " saved")
                );
            }
            catch (Exception ex)
            {
                Debug.Print("  Failed to save troop description: " + ex);
            }
        }


        private void CopyToClipboardSafe(string text)
        {
            try
            {
                var thread = new Thread(() =>
                {
                    try
                    {
                        Clipboard.SetText(text);
                    }
                    catch (Exception ex)
                    {
                        Debug.Print("Clipboard thread error: " + ex);
                    }
                });

                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
                thread.Join();
            }
            catch (Exception ex)
            {
                Debug.Print("Clipboard copy failed: " + ex);
            }
        }


        [DataSourceProperty]
        public bool ExampleSpriteVisible
        {
            get => _exampleSpriteVisible;
            set
            {
                if (value != _exampleSpriteVisible)
                {
                    _exampleSpriteVisible = value;
                    ViewModel.OnPropertyChangedWithValue(value);
                }
            }
        }

        [DataSourceProperty]
        public HintViewModel TroopsDescriptionSpriteHint
        {
            get => _exampleSpriteHint;
            set
            {
                if (value != _exampleSpriteHint)
                {
                    _exampleSpriteHint = value;
                    ViewModel.OnPropertyChangedWithValue<HintViewModel>(value, "TroopsDescriptionSpriteHint");
                }
            }
        }

        public static class TroopDescriptionStrings
        {
            private static Dictionary<string, string> _strings = new Dictionary<string, string>();

            public static void Load(string xmlPath)
            {
                if (!File.Exists(xmlPath))
                {
                    Debug.Print($" TroopsDescriptionMod: XML file not found: {xmlPath}");
                    return;
                }

                XDocument doc = XDocument.Load(xmlPath);
                foreach (var elem in doc.Descendants("string"))
                {
                    string id = elem.Attribute("id")?.Value;
                    string text = elem.Attribute("text")?.Value;
                    if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(text))
                    {
                        _strings[id] = text;
                        Debug.Print($"  TroopsDescriptionMod: Loaded {id}");
                    }
                }

                Debug.Print($" TroopsDescriptionMod: Total strings loaded: {_strings.Count}");
            }

            public static string GetDescriptionForTroop(string troopId)
            {
                string modFolder = Path.Combine(BasePath.Name, "Modules", "TroopsDescriptionMod", "ModuleData");
                string xmlPath = Path.Combine(modFolder, "troops_description_mod_strings.xml");
                Load(xmlPath);

                string key = $"troopsdescriptionmod.{troopId}_description";
                return _strings.ContainsKey(key) ? _strings[key] : null;
            }

        }

    }
}
