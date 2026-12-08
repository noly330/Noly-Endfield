using System;
using System.Collections.Generic;

namespace Endfield.Core.Reactive
{
    /// <summary>订阅句柄容器：统一退订，可重复 Dispose（幂等）。</summary>
    public sealed class CompositeDisposable : IDisposable
    {
        private readonly List<IDisposable> _items = new();
        private bool _disposed;

        public void Add(IDisposable item)
        {
            if (item == null) return;

            // 已经收摊了，晚到的句柄直接释放（异步订阅回来时视图可能已销毁）
            if (_disposed)
            {
                item.Dispose();
                return;
            }

            _items.Add(item);
        }

        public void Clear()
        {
            for (int i = 0; i < _items.Count; i++) _items[i]?.Dispose();
            _items.Clear();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Clear();
        }
    }

    public static class DisposableExtensions
    {
        /// <summary>把句柄交给容器统一管理，便于链式书写：prop.Subscribe(...).AddTo(bag)。</summary>
        public static T AddTo<T>(this T disposable, CompositeDisposable bag) where T : IDisposable
        {
            bag?.Add(disposable);
            return disposable;
        }
    }
}
