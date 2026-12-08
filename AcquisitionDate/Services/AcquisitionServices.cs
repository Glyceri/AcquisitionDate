using AcquisitionDate.AcquisitionDate.Services.ServiceWrappers;
using AcquisitionDate.AcquisitionDate.Services.ServiceWrappers.Interfaces;
using AcquisitionDate.Services.Interfaces;
using AcquisitionDate.Services.Wrappers;

namespace AcquisitionDate.Services;

internal class AcquisitionServices : IAcquisitionServices
{
    public IBackupService      Backup             { get; }
    public IPetLog             PetLog             { get; }
    public Configuration       Configuration      { get; }
    public ISheets             Sheets             { get; }
    public IStringBuilder      StringBuilder      { get; }
    public IJournalLinkHandler JournalLinkHandler { get; }

    public AcquisitionServices()
    {
        PetLog             = new PetLogWrapper(PluginHandlers.PluginLog);
        Backup             = new BackupWrapper();
        Configuration      = PluginHandlers.PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        Sheets             = new SheetsWrapper();
        StringBuilder      = new StringBuilder(Configuration);
        JournalLinkHandler = new JournalLinkHandler(PetLog);
    }
}
