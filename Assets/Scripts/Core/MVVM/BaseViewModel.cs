using System;
using Endfield.Core.Reactive;

namespace Endfield.Core.MVVM
{
    /// <summary>
    /// ViewModel 基类：持订阅、统一收尸。由容器以 Transient 注册，
    /// 每次打开界面都是新实例，状态不跨次残留。
    /// </summary>
    public abstract class BaseViewModel : IDisposable
    {
        /// <summary>VM 自己订阅的业务事件放这里，Dispose 时统一退订。</summary>
        protected readonly CompositeDisposable Subscriptions = new();

        private bool _disposed;

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            OnDispose();
            Subscriptions.Dispose();
        }

        /// <summary>子类在此释放自建资源（命令、计时器等）。</summary>
        protected virtual void OnDispose() { }
    }
}
