using System.Collections;
using System.Reflection;
using System.Text.Json;
using HOTASTrimUtility;
using Vortice.DirectInput;

internal static class Program
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly Type FormType = typeof(Form1);

    [STAThread]
    private static int Main()
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        try
        {
            using var form = (Form1)Activator.CreateInstance(FormType, Private, null,
                new object?[] { true, null, true }, null)!;
            Type actionType = FormType.GetNestedType("TrimAction", BindingFlags.NonPublic)!;
            Type profileType = FormType.GetNestedType("SavedBindingsFile", BindingFlags.NonPublic)!;
            object noseUp = Enum.Parse(actionType, "NoseUp");
            object store = Enum.Parse(actionType, "StoreCurrentTrim");

            Check(((IDictionary)Field(form, "_devices")!).Count == 0,
                "Capture test has no HOTAS device");
            Call(form, "BeginBinding", noseUp);
            Check(Field(form, "_captureAction") is not null,
                "Capture can start without a HOTAS device");
            Call(form, "Form1_KeyDown", null!, new KeyEventArgs(Keys.K));
            Check(Field(form, "_captureAction") is null,
                "Keyboard key completes capture");
            object rollLeft = Enum.Parse(actionType, "RollLeft");
            Call(form, "BeginBinding", rollLeft);
            Check((bool)Call(form, "ProcessDialogKey", Keys.Left)!,
                "Arrow key can be captured before dialog navigation");

            object saved = Call(form, "CaptureCurrentProfile")!;
            string json = JsonSerializer.Serialize(saved, profileType);
            Check(!json.Contains("\"Kind\":\"Keyboard\""),
                "Removed trim binding is omitted from profile JSON");
            Call(form, "ApplySavedProfile", JsonSerializer.Deserialize(json, profileType)!);
            Check(!((IDictionary)Field(form, "_bindings")!).Contains(noseUp),
                "Removed trim binding cannot load from profile JSON");
            const string legacy = """{"Version":13,"Bindings":{"NoseUp":{"Trigger":{"DeviceGuid":"11111111-1111-1111-1111-111111111111","DeviceName":"Old HOTAS","Kind":"Button","Index":0,"PovDirection":"Center"}}}}""";
            Call(form, "ApplySavedProfile", JsonSerializer.Deserialize(legacy, profileType)!);
            Check(((IDictionary)Field(form, "_bindings")!).Count == 0,
                "Legacy profile cannot restore a virtual trim assignment");

            SetField(form, "_pitchTrim", 0d);
            var current = (HashSet<int>)Field(form, "_keyboardKeysDown")!;
            var previous = (HashSet<int>)Field(form, "_previousKeyboardKeysDown")!;
            var noControllers = new Dictionary<Guid, JoystickState>();
            current.Add((int)Keys.K);
            Call(form, "ProcessTrimBindings", noControllers);
            double step = (double)Field(form, "_pitchTrim")!;
            Check(step == 0, "Legacy keyboard trim binding cannot add an offset");
            previous.Add((int)Keys.K);
            Call(form, "ProcessTrimBindings", noControllers);
            Check((double)Field(form, "_pitchTrim")! == step,
                "Held key does not add another tap step");
            current.Clear();
            Call(form, "ProcessTrimBindings", noControllers);
            previous.Clear(); current.Add((int)Keys.K);
            Call(form, "ProcessTrimBindings", noControllers);
            Check((double)Field(form, "_pitchTrim")! == 0,
                "Repeated keyboard press cannot add trim");
            current.Clear();
            Call(form, "ProcessTrimBindings", noControllers);
            previous.Clear(); current.Add((int)Keys.K);
            SetField(form, "_foreignChordSuppressed", true);
            Call(form, "ProcessTrimBindings", noControllers);
            Check((double)Field(form, "_pitchTrim")! == 0,
                "Suppressed input cannot restore virtual trim");
            SetField(form, "_foreignChordSuppressed", false);

            // Store Trim and Flight Assistant must still reject an identical key.
            Call(form, "BeginBinding", store);
            Call(form, "Form1_KeyDown", null!, new KeyEventArgs(Keys.K));
            Check((double)Field(form, "_pitchTrim")! == 0,
                "Store Trim binding cannot change axis output");
            Console.WriteLine("Legacy keyboard trim migration and disabled-output checks passed.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception);
            return 1;
        }
    }

    private static object? Field(object instance, string name) =>
        FormType.GetField(name, Private)!.GetValue(instance);

    private static void SetField(object instance, string name, object value) =>
        FormType.GetField(name, Private)!.SetValue(instance, value);

    private static object? Call(object instance, string name, params object[] args) =>
        FormType.GetMethod(name, Private)!.Invoke(instance, args);

    private static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        Console.WriteLine("PASS " + description);
    }
}
