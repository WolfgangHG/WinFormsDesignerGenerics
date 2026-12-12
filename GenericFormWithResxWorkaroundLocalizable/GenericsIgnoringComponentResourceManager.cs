using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace GenericFormWithResxWorkaroundLocalizable
{
  /// <summary>
  /// Provides resource access for a type using its assembly and a resource base name without generic arity.
  /// </summary>
  public class GenericsIgnoringComponentResourceManager : ComponentResourceManager
  {
    /// <summary>
    /// Initializes a resource manager for resources associated with the specified type.
    /// </summary>
    /// <param name="t">The type whose assembly and name identify the resources.
    /// If the type has generic type parameters, those are removed when searching for resources.</param>
    public GenericsIgnoringComponentResourceManager(Type t) : base()
    {
      base.MainAssembly = t.Assembly;

      //Set the field "BaseNameField" to a different value, that is somehow hidden:
      //base.BaseNameField = t.Name;

      string? nameSpace = t.Namespace;
      char c = Type.Delimiter;
      string typeName = t.Name;
      //Remove generic declaration (backtick).
      if (typeName.Contains("`"))
      {
        int indexOfBacktick = typeName.IndexOf("`");
        typeName = typeName.Substring(0, indexOfBacktick);
      }
      //Build the full type name without generics: "Namespace.TypeName":
      string fullTypeNameWithoutGenerics = nameSpace is null
          ? t.Name
          : string.Concat(nameSpace, new ReadOnlySpan<char>(in c), typeName);

      //Assign type type name to the field "BaseNameField":
      FieldInfo? field = typeof(ResourceManager).GetField("BaseNameField", BindingFlags.Instance | BindingFlags.NonPublic);
      if (field == null)
      {
        throw new NullReferenceException("Could not find field");
      }
      field.SetValue(this, fullTypeNameWithoutGenerics);
     
      //Now invoke the private function "CommonAssemblyInit()":
      MethodInfo? method = typeof(ResourceManager).GetMethod("CommonAssemblyInit", BindingFlags.Instance | BindingFlags.NonPublic);
      if (method == null)
      {
        throw new NullReferenceException("Could not find method");
      }
      method.Invoke(this, null);
    }
  }
}
