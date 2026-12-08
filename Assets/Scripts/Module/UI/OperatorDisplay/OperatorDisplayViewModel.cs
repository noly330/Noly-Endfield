
using System;
using System.Collections.Generic;
using Endfield.Core.MVVM;
using Endfield.Core.Reactive;
using Endfield.Data.Catalog;
using Endfield.Data.User;
using UnityEngine;
namespace Endfield.Module.UI
{
    public class OperatorDisplayViewModel : BaseViewModel
    {
        public BindableProperty<string> Name { get; } = new(string.Empty);
        public BindableProperty<float> Hp { get; } = new();
        public BindableProperty<float> Atk { get; } = new();
        public BindableProperty<float> Def { get; } = new();
        public BindableProperty<int> Stars { get; } = new();
        public BindableProperty<int> SelectedId { get; } = new();
        public BindableProperty<OperatorSO> CurrentOperator { get; } = new();

        /// <summary>玩家拥有的干员 id，顺序即头像条顺序。</summary>
        public IReadOnlyList<int> OwnedIds { get; private set; } = Array.Empty<int>();

        /// <summary>每次打开界面调用：读玩家数据并回到第一个干员。</summary>
        public void Load()
        {
            var owned = UserDataService.Instance.Current?.ownedOperatorIds;
            OwnedIds = owned ?? (IReadOnlyList<int>)Array.Empty<int>();
            Apply(OwnedIds.Count > 0 ? OwnedIds[0] : 0);
        }

        public void Select(int id) => Apply(id);

        public Sprite GetAvatar(int id) => OperatorCatalog.Get(id)?.displayData?.avatar;

        private void Apply(int id)
        {
            var so = OperatorCatalog.Get(id);
            var display = so?.displayData;
            var attr = so?.attributeData;

            CurrentOperator.Value = so;
            SelectedId.Value = id;
            Name.Value = display != null && !string.IsNullOrEmpty(display.name)
                ? display.name
                : so?.name ?? string.Empty;
            Hp.Value = attr?.maxHp ?? 0f;
            Atk.Value = attr?.atk ?? 0f;
            Def.Value = attr?.def ?? 0f;
            Stars.Value = display?.starLevel ?? 0;
        }
    }
    
}