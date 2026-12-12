using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace GenericFormWithResxWorkaround
{
  /// <summary>
  /// Provides resource access for a type using its assembly and a resource base name without generic arity.
  /// </summary>
  public class GenericsIgnoringResourceManager : ResourceManager
  {
    /// <summary>
    /// Initializes a resource manager for resources associated with the specified type.
    /// </summary>
    /// <param name="t">The type whose assembly and name identify the resources.
    /// If the type has generic type parameters, those are removed when searching for resources.</param>
    public GenericsIgnoringResourceManager(Type t) : base(GetTypeName(t), t.Assembly)
    {

    }

    /// <summary>
    /// Builds a type name that the base class uses for looking up resources.
    /// </summary>
    /// <param name="t"></param>
    /// <returns></returns>
    private static string GetTypeName(Type t)
    {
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


      return fullTypeNameWithoutGenerics;
    }
  }
}