namespace TrayHub;

/// <summary>系统设置变更广播抽象（WM_SETTINGCHANGE），便于单元测试。</summary>
public interface ISettingChangeBroadcaster
{
    void Broadcast(string setting);
}
