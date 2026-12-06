using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Architect.Content.Preloads;
using Architect.Utils;
using BepInEx;
using UnityEngine;

namespace Architect.Events.Blocks.Outputs;

public class SimpleShopBlock : CollectionBlock<SimpleShopBlock.ShopItemBlock>
{
    protected override string Name => "Simple Shop";

    private static SimpleShopMenu _shopPrefab;

    protected override float GapOffset => 20; 
    protected override float AddOffset => 25; 

    public static void Init()
    {
        PreloadManager.RegisterPreload(new BasicPreload("shopui_assets_all.bundle", "Assets/Prefabs/UI/Shop/Simple Shop Menu.prefab",
            o =>
            {
                _shopPrefab = o.GetComponent<SimpleShopMenu>();
            }, notSceneBundle: true));
    }
    
    protected override IEnumerable<string> Inputs => ["Open"];
    protected override int InputCount => 2;

    protected override string ChildName => "Simple Shop Item";
    protected override bool NeedsGap => true;

    public string ShopName = string.Empty;
    public bool CloseOnPurchase;

    private SimpleShop _shopOwner;

    public bool TakeControl = true;

    public override GameObject SetupReference()
    {
        var obj = new GameObject("[Architect] Shop Object");
        obj.SetActive(false);
        _shopOwner = obj.AddComponent<SimpleShop>();
        _shopOwner.shopTitle = (LocalStr)ShopName;
        _shopOwner.Block = this;
        _shopOwner.shopMenuPrefab = _shopPrefab;
        return obj;
    }
    
    protected override void Trigger(string trigger)
    {
        ArchitectPlugin.Instance.StartCoroutine(Coroutine());
    }

    private bool _open;
    
    private IEnumerator Coroutine()
    {
        if (TakeControl)
        {
            yield return HeroController.instance.FreeControl(_ => !GameManager.instance.isPaused);
            HeroController.instance.RelinquishControl();
        }

        _open = true;
        _shopOwner.gameObject.SetActive(true);
        _shopOwner.OpenMenu();

        if (TakeControl)
        {
            yield return new WaitUntil(() => !_open);
            HeroController.instance.RegainControl();
        }
    }
    
    public class ShopItemBlock : ChildBlock, ISimpleShopItem
    {
        public string ItemId = "Rosary_Set_Small";
        public string ItemName = string.Empty;
        public int Cost = 80;

        public override void Reset()
        {
            ItemId = "Rosary_Set_Small";
            ItemName = string.Empty;
            Cost = 80;
        }
        
        protected override IEnumerable<(string, string)> InputVars => [("Available", "Boolean")];
        protected override IEnumerable<string> Outputs => ["OnPurchase"];

        public void Purchase()
        {
            Event("OnPurchase");
        }
        
        public string GetDisplayName()
        {
            if (ItemName.IsNullOrWhiteSpace())
            {
                var item = MiscUtils.GetSavedItem(ItemId);
                if (item) return item.GetPopupName();
            }

            return ItemName;
        }

        public Sprite GetIcon()
        {
            var item = MiscUtils.GetSavedItem(ItemId);
            return item ? item.GetPopupIcon() : null;
        }

        public int GetCost() => Cost;

        public bool DelayPurchase() => false;
    }

    private class SimpleShop : SimpleShopMenuOwner
    {
        public SimpleShopBlock Block;
        
        public override List<ISimpleShopItem> GetItems()
        {
            return Block.Children.Children
                .Where(b => b.GetVariable<bool>("Available", true))
                .OfType<ISimpleShopItem>().ToList();
        }

        public override void OnPurchasedItem(int itemIndex)
        {
            if (GetItems()[itemIndex] is ShopItemBlock b) b.Purchase();
        }

        public override bool ClosePaneOnPurchase => Block.CloseOnPurchase;

        private void Awake()
        {
            ClosedPurchase += Closed;
            ClosedNoPurchase += Closed;
        }

        private void Closed()
        {
            Block._open = false;
        }
    }
}