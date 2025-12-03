using TaleWorlds.MountAndBlade;
using TaleWorlds.Library;  
using static TroopsDescriptionMod.EncyclopediaUnitPageVMMixin;
using System.IO;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;
using Bannerlord.UIExtenderEx.ViewModels;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;


namespace TroopsDescriptionMod
{
   
    public class SubModule : MBSubModuleBase
    {
       
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();


            var extender = new Bannerlord.UIExtenderEx.UIExtender("TroopsDescriptionMod");
            extender.Register(typeof(SubModule).Assembly);
            extender.Enable();

            Debug.Print("  TroopsDescriptionMod: UIExtender ENABLED");
            string modFolder = Path.Combine(BasePath.Name, "Modules", "TroopsDescriptionMod", "ModuleData");
            string xmlPath = Path.Combine(modFolder, "troops_description_mod_strings.xml");
            TroopDescriptionStrings.Load(xmlPath);


        }
        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            var message = $"TroopsDescriptionMod Loaded";
            InformationManager.DisplayMessage(new InformationMessage(message, Color.FromUint(4282569842U)));
        }
    }


    [PrefabExtension(
       "EncyclopediaUnitPage",
       "descendant::Widget[./Children/ButtonWidget[@Id='BookmarkButton']]/Children"
   )]
    internal sealed class EncyclopediaUnitPage_Troop_DescriptionPatch : PrefabExtensionInsertPatch
    {
        [PrefabExtensionFileName]
        public string FileName => "Encyclopedia_Troop_Description_Widget";
        public override InsertType Type => InsertType.Child;
        public override int Index => 99;
    }

    [ViewModelMixin]
    public sealed class UnitPageScreen : BaseViewModelMixin<EncyclopediaUnitPageVM>
    {
        public UnitPageScreen(EncyclopediaUnitPageVM vm)
            : base(vm)
        {

        }

    }
  

}