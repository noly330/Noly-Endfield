using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Endfield.Core.MVVM;
using Endfield.Core.Reactive;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using Object = UnityEngine.Object;

namespace Endfield.Core
{
    public abstract class BaseView : IView
    {
        protected virtual int SortOrder => 0;
        [Inject]
        protected IObjectResolver Container { get; set; }  //在UIManager.OpenView时注入
        protected Transform RootTransform { get; private set; }
        protected GameObject RootGameObject => RootTransform == null ? null : RootTransform.gameObject;
        /// <summary>是否显示中。</summary>
        public bool IsVisible => RootGameObject != null && RootGameObject.activeSelf;
        /// <summary>视图级资源作用域：由 UIManager 创建并移交，视图销毁时统一释放。</summary>
        protected ResourceScope Scope { get; private set; }
        //组件缓存
        private readonly Dictionary<string, Component> _componentCache = new Dictionary<string, Component>();
        // 由本视图创建的子 Widget：销毁视图时一并销毁，确保它们的资源作用域被释放
        private readonly List<BaseWidget> _widgets = new();
        /// <summary>绑定句柄容器：Destroy 时统一退订。</summary>
        protected readonly CompositeDisposable Bindings = new();

        public virtual async UniTask Initialize(Transform root, ResourceScope scope = null)
        {
            Scope = scope;
            RootTransform = root;

            if (SortOrder > 0)
            {
                if (!RootTransform.TryGetComponent<Canvas>(out var canvas))
                {
                    canvas = RootTransform.AddComponent<Canvas>();
                    RootTransform.AddComponent<CanvasRenderer>();
                    RootTransform.AddComponent<GraphicRaycaster>();
                }
                //无视父级，独立控制自己的渲染顺序
                canvas.overrideSorting = true;
                canvas.sortingOrder = SortOrder;
            }

            await OnInit(root);
        }
        public virtual void Show(object data = null)
        {
            if (RootGameObject == null) return;
            //防御性编程
            if (!RootGameObject.TryGetComponent<Canvas>(out _))
            {
                RootGameObject.AddComponent<Canvas>();
                RootGameObject.AddComponent<GraphicRaycaster>();
            }
            RootGameObject.SetActive(true);
            OnShown(data);

        }
        public virtual void Hide()
        {
            if (RootGameObject != null) RootGameObject.SetActive(false);
            OnHidden();
        }
        public virtual void Destroy()
        {
            if (RootTransform == null && Scope == null) return;   // 幂等：重复 Destroy 直接忽略

            OnHidden();
            OnDestroy();
            Bindings.Dispose();

            foreach (var widget in _widgets)
                widget.Destroy();
            _widgets.Clear();

            if (RootGameObject != null) Object.Destroy(RootGameObject);
            _componentCache.Clear();

            Scope?.Dispose();
            Scope = null;

            RootTransform = null;
        }

        /// <summary>
        /// 获取 UI 组件（泛型版本）。这是操作 UI 的核心方法。
        /// </summary>
        protected T GetComponent<T>(string path = "", Transform parent = null) where T : Component
        {
            string cacheKey = $"{path}_{typeof(T).Name}";
            if (_componentCache.TryGetValue(cacheKey, out var cachedComp))
            {
                return cachedComp as T;
            }
            Transform root = parent == null ? RootTransform : parent;
            Transform target = string.IsNullOrEmpty(path) ? root : root.Find(path);
            if (target == null)
            {
                Debug.LogError($"[BaseView] Path not found: {path} in {root.name}");
                return null;
            }

            var comp = target.GetComponent<T>();
            if (comp == null)
            {
                Debug.LogError($"[BaseView] Path not found: {path} in {root.name}");
                return null;
            }

            _componentCache[cacheKey] = comp;
            return comp;
        }

        public async UniTask<T> SetWidget<T>(ViewEntry entry, Transform parent) where T : BaseWidget
        {
            if (Container.Resolve(entry.ViewType) is T widget)
            {
                await widget.Initialize(parent);
                _widgets.Add(widget);
                return widget;
            }
            Debug.LogError($"[BaseView] View not found: {entry.ViewType}");
            return null;
        }

        /// <summary>
        /// 订阅可绑定属性，并用当前值立即刷新一次。句柄自动进 Bindings，视图销毁时统一退订。
        /// </summary>
        protected void Bind<T>(BindableProperty<T> property, Action<T> handler)
        {
            //语法糖，也就是addto的方法，如果不用语法糖要这样写：
            // 编译器实际生成：
            //DisposableExtensions.AddTo(
            //    property.Subscribe(handler, invokeNow: true),   // 第 1 个参数
            //    Bindings                                        // 第 2 个参数
            //);
            property?.Subscribe(handler, invokeNow: true).AddTo(Bindings);
        }

        /// <summary>
        /// 初始化
        /// </summary>
        protected virtual UniTask OnInit(Transform root) => UniTask.CompletedTask;

        /// <summary>
        /// 子类可重写，处理显示逻辑
        /// </summary>
        protected virtual void OnShown(object data)
        {
        }

        /// <summary>
        /// 子类可重写，处理隐藏逻辑
        /// </summary>
        protected virtual void OnHidden()
        {
        }

        /// <summary>
        /// 子类可重写，处理销毁逻辑
        /// </summary>
        protected virtual void OnDestroy()
        {
        }
    }

    /// <summary>
    /// 带 ViewModel 的视图基类。ViewModel 由 VContainer 以 Transient 注入：
    /// 每次打开界面拿到新实例，Destroy 时一并 Dispose。
    /// </summary>
    public abstract class BaseView<TViewModel> : BaseView where TViewModel : BaseViewModel
    {
        [Inject] protected TViewModel ViewModel { get; set; }

        public override async UniTask Initialize(Transform root, ResourceScope scope = null)
        {
            // 泛型基类上的成员注入依赖容器实现，这里兜底一次
            if (ViewModel == null) ViewModel = Container.Resolve<TViewModel>();
            await base.Initialize(root, scope);
        }

        public override void Destroy()
        {
            base.Destroy();
            ViewModel?.Dispose();
            ViewModel = null;
        }
    }
}