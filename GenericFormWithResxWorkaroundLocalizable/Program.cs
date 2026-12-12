namespace GenericFormWithResxWorkaroundLocalizable
{
  internal static class Program
  {
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
      // To customize application configuration such as set high DPI settings or default font,
      // see https://aka.ms/applicationconfiguration.
      ApplicationConfiguration.Initialize();

      //For localization testing:
      //Default locale: english texts:
      //System.Globalization.CultureInfo.CurrentUICulture = new System.Globalization.CultureInfo("en-US");
      //System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.CurrentUICulture;

      //Force german locale:
      //System.Globalization.CultureInfo.CurrentUICulture = new System.Globalization.CultureInfo("de-DE");
      //System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.CurrentUICulture;


      FormGeneric<BaseClass> formGeneric = new FormGeneric<BaseClass>();
      formGeneric.SetItem(new ChildClass { Name = "Item", IntegerVal = 5 });
      
      Application.Run(formGeneric);
    }
  }
}