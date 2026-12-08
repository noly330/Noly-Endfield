using Cysharp.Threading.Tasks;
using Endfield.Core;
using Endfield.Core.Pool;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Endfield.Module.UI
{
    /// <summary>
    /// 干员展示界面
    /// </summary>
    public class OperatorDisplayView : BaseView<OperatorDisplayViewModel>
    {
        private const string AvatarItemAddress = "Assets/Res/Prefab/UI/OperatorDisplay/AvatarItem.prefab";
        private const float AvatarItemSpacing = 12f;   // 格子间距
        private RectTransform _starSample;
        private VirtualScrollList<OperatorAvatarItem> _scrollList;
        private OperatorPreview _preview;
        private bool _escSubscribed;

        private TextMeshProUGUI _name;
        private TextMeshProUGUI _hp;
        private TextMeshProUGUI _atk;
        private TextMeshProUGUI _def;
        private RectTransform _starLevelRoot;


        protected override async UniTask OnInit(Transform root)
        {
            _name = GetComponent<TextMeshProUGUI>("Left/Header/Name");
            _hp = GetComponent<TextMeshProUGUI>("Left/Attribute/BaseAttribute/Health/Value");
            _atk = GetComponent<TextMeshProUGUI>("Left/Attribute/BaseAttribute/Attack/Value");
            _def = GetComponent<TextMeshProUGUI>("Left/Attribute/BaseAttribute/Defense/Value");

            _starLevelRoot = GetComponent<RectTransform>("Left/Header/StarLevel");
            if (_starLevelRoot != null && _starLevelRoot.childCount > 0)
            {
                _starSample = _starLevelRoot.GetChild(0).GetComponent<RectTransform>();
                _starSample.gameObject.SetActive(false);
            }

            ViewModel.Load();

            Bind(ViewModel.Name, OnNameChanged);
            Bind(ViewModel.Hp, OnHpChanged);
            Bind(ViewModel.Atk, OnAtkChanged);
            Bind(ViewModel.Def, OnDefChanged);
            Bind(ViewModel.Stars, SetStars);
            Bind(ViewModel.SelectedId, OnSelectedIdChanged);
            Bind(ViewModel.CurrentOperator, OnCurrentOperatorChanged);

            await InitAvatarList();
            await InitPreview();
        }
        private void OnNameChanged(string v) => _name.text = v;
        private void OnHpChanged(float v) => _hp.text = v.ToString();
        private void OnAtkChanged(float v) => _atk.text = v.ToString();
        private void OnDefChanged(float v) => _def.text = v.ToString();
        private void OnSelectedIdChanged(int _) => _scrollList?.RebindVisible();

        private void OnCurrentOperatorChanged(OperatorSO so)
        {
            if (_preview == null || so == null) return;
            _preview.Display(so).Forget();
        }

        /// <summary>初始化中区 3D 预览：RawImage → 透明 RT 显示角色模型。</summary>
        private async UniTask InitPreview()
        {
            var rawImage = GetComponent<RawImage>("Mid/ModelImage");
            if (rawImage == null) return;

            _preview = new OperatorPreview();
            var rect = rawImage.rectTransform.rect;
            _preview.SetRenderTextureSize(Mathf.RoundToInt(rect.width), Mathf.RoundToInt(rect.height));
            rawImage.texture = _preview.TargetTexture;

            await _preview.Display(ViewModel.CurrentOperator.Value);
        }

        /// <summary>初始化顶部干员头像虚拟滚动列表。</summary>
        private async UniTask InitAvatarList()
        {
            var scroll = GetComponent<ScrollRect>("Top/ScrollView");
            if (scroll == null) return;

            var pool = await PrefabPoolManager.Instance.GetPoolAsync<OperatorAvatarItem>(AvatarItemAddress);
            if (pool == null) return;

            //格子步长 = 间距 + 量取的格子宽度
            float itemStep = AvatarItemSpacing + MeasureItemWidth(pool);
            _scrollList = new VirtualScrollList<OperatorAvatarItem>(scroll, itemStep, pool, (i, auatarItem) =>
            {
                //把显示干员的函数委托传进去
                int id = ViewModel.OwnedIds[i];
                auatarItem.Setup(id, ViewModel.GetAvatar(id), selected: id == ViewModel.SelectedId.Value, OnSelectAvatar);
            });
            _scrollList.SetCount(ViewModel.OwnedIds?.Count ?? 0);
        }

        /// <summary>从格子 prefab 量取宽度（借一个实例量完即还）。</summary>
        private float MeasureItemWidth(PrefabPool<OperatorAvatarItem> pool)
        {
            var probe = pool.Get();
            float width = ((RectTransform)probe.transform).rect.width;
            pool.Release(probe);
            return width;
        }

        /// <summary>点击头像 → 切换当前干员 → 刷新左区 + 更新高亮 + 换预览模型。</summary>
        private void OnSelectAvatar(int id)
        {
            ViewModel.Select(id);
        }

        protected override void OnShown(object data)
        {
            base.OnShown(data);

            ViewModel.Load();                 // 重开复位到第一个干员；属性没变不会重复刷新

            if (InputService.Current != null)
            {
                InputService.Current.OnCloseView += OnEscape;
                _escSubscribed = true;
            }
            InputService.Current?.SetPlayerInputEnabled(false);   // 打开 → 冻结角色输入
            _preview?.SetVisible(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        protected override void OnHidden()
        {
            base.OnHidden();
            UnsubscribeEscape();
            InputService.Current?.SetPlayerInputEnabled(true);    // 关闭 → 解冻
            _preview?.SetVisible(false);
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            _scrollList?.Dispose();
            _preview?.Dispose();
            UnsubscribeEscape();
            InputService.Current?.SetPlayerInputEnabled(true);
        }

        private void UnsubscribeEscape()
        {
            if (_escSubscribed && InputService.Current != null)
                InputService.Current.OnCloseView -= OnEscape;
            _escSubscribed = false;
        }

        private void OnEscape()
            => UIManager.Instance.CloseView(UIRegister.OperatorDisplayView);

        /// <summary>
        /// 星级显示：隐藏 sample 模板，按星级复制 starLevel 个星图标。
        /// </summary>
        private void SetStars(int starLevel)
        {
            if (_starSample == null) return;

            for (int i = _starLevelRoot.childCount - 1; i >= 0; i--)
            {
                if (_starLevelRoot.GetChild(i) != _starSample)
                    Object.Destroy(_starLevelRoot.GetChild(i).gameObject);
            }

            for (int i = 0; i < starLevel; i++)
                Object.Instantiate(_starSample, _starLevelRoot).gameObject.SetActive(true);
        }
    }
}
