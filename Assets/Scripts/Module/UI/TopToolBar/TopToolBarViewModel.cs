using Cysharp.Threading.Tasks;
using Endfield.Core;
using Endfield.Core.MVVM;

namespace Endfield.Module.UI
{
    /// <summary>
    /// 顶部工具条的导航意图：决定打开哪个界面、放在哪一层。
    /// 其余按钮（背包 / 活动 / 任务 / 队伍 / 商店 / 抽卡）对应界面尚未实现，
    /// 等 UIRegister 里登记后再在这里加方法，View 结构不用变。
    /// </summary>
    public class TopToolBarViewModel : BaseViewModel
    {
        /// <summary>打开干员展示界面：按钮与 C 键共用这个入口。</summary>
        public void OpenOperatorDisplay()
            => UIManager.Instance.OpenView(UIRegister.OperatorDisplayView, layer: UILayer.Top).Forget();
    }
}
