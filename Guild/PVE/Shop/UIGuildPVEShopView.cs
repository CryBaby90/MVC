using HotFix_Project.Model;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPVEShopView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void OnItemClick(ShopTapModel tap, GoodsModel model);
        }

        [SerializeField] UIButton _closeBtn;
        [SerializeField] UILayerShopMono _shop;

        public struct ViewData {
            public ActivityShopComponent ShopComponent;
            public IReadOnlyList<ShopTapModel> ShopList;
        }

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);
            Init();
            if (param is UIParam<ViewData> uiParam) {
                _shop?.SetData(uiParam.Value.ShopComponent, uiParam.Value.ShopList, this.Controller, OnItemClick, currencyCondition: false);
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _closeBtn?.Dispose();
        }

        private void Init() {
            _closeBtn?.Setup(ClickCloseBtn);
        }

        private void ClickCloseBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void OnItemClick(ShopTapModel shopModel, GoodsModel goodsModel) {
            (_clickEvent as IViewEvent)?.OnItemClick(shopModel, goodsModel);
        }

        public void UpdatShopView(bool isAutoScroll = false) {
            _shop?.UpdateShopView(isAutoScroll);
        }
    }
}
