using System;
using System.Collections.Generic;

namespace Endfield.Core.Reactive
{

    public class BindableProperty<T>
    {
        private T _value;
        public BindableProperty(T initialValue = default)
        {
            _value = initialValue;
        }
        public Action<T> OnValueChanged;

        public T Value
        {
            get => _value;
            set
            {
                // 用 EqualityComparer 而不是 value.Equals(_value)：
                // 引用类型为 null 时直接 .Equals 会空引用
                if (EqualityComparer<T>.Default.Equals(_value, value))
                    return;

                _value = value;
                OnValueChanged?.Invoke(value);

            }
        }

        /// <summary>
        /// 订阅变化。
        /// 返回的句柄调用Dispose 即退订。
        /// </summary>
        public IDisposable Subscribe(Action<T> handler, bool invokeNow = false)
        {
            if (handler == null) return null;

            OnValueChanged += handler;
            if (invokeNow) handler(_value);

            return new Subscription(this, handler);
        }

        /// <summary>收据：谁拿到它谁负责退订。</summary>
        private sealed class Subscription : IDisposable
        {
            private BindableProperty<T> _owner;
            private Action<T> _handler;

            public Subscription(BindableProperty<T> owner, Action<T> handler)
            {
                _owner = owner;
                _handler = handler;
            }

            public void Dispose()
            {
                if (_handler == null) return;      // 幂等：撕过的收据再撕没反应
                _owner.OnValueChanged -= _handler;
                _owner = null;                     // 断开引用，方便 GC
                _handler = null;
            }
        }

    }
}
