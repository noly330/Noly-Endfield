using Cysharp.Threading.Tasks;
using Endfield.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Endfield.Module.UI
{
    /// <summary>
    /// 顶部工具条（View）：只缓存按钮，把点击与快捷键转发给 ViewModel。
    /// 界面导航的决策在 <see cref="TopToolBarViewModel"/>，这里不做打开界面的决定。
    /// </summary>
    public class TopToolBarView : BaseView<TopToolBarViewModel>
    {
        private Button _bagBtn, _activityBtn, _missionBtn,
        _teamBtn, _shopBtn, _operatorBtn, _gachaBtn;

        protected override UniTask OnInit(Transform root)
        {
            base.OnInit(root);

            _bagBtn = GetComponent<Button>("Main/Buttoms/OpenBag");
            _activityBtn = GetComponent<Button>("Main/Buttoms/OpenActivity");
            _missionBtn = GetComponent<Button>("Main/Buttoms/OpenMission");
            _teamBtn = GetComponent<Button>("Main/Buttoms/OpenTeam");
            _shopBtn = GetComponent<Button>("Main/Buttoms/OpenShop");
            _operatorBtn = GetComponent<Button>("Main/Buttoms/OpenOperator");
            _gachaBtn = GetComponent<Button>("Main/Buttoms/OpenGacha");

            // 已实现的入口：按钮
            _operatorBtn.onClick.AddListener(ViewModel.OpenOperatorDisplay);

            // 同一个入口的快捷键：输入事件由 View 转给 VM
            if (InputService.Current != null)
                InputService.Current.OnOpenOperatorDisplay += OnOpenOperatorRequested;

            return UniTask.CompletedTask;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (InputService.Current != null)
                InputService.Current.OnOpenOperatorDisplay -= OnOpenOperatorRequested;
        }

        /// <summary>C 键请求 → 走和按钮相同的 VM 方法。</summary>
        private void OnOpenOperatorRequested() => ViewModel.OpenOperatorDisplay();
    }
}
