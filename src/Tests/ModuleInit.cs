public static class ModuleInit
{
    [ModuleInitializer]
    public static void Init()
    {
        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
        VerifierSettings.NameForParameter<FindGroup>(_ => _.Method.Name);
        VerifierSettings.InitializePlugins();
    }
}