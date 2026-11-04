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
            Check(json.Contains("\"Kind\":\"Keyboard\""),
                "Keyboard binding is written to profile JSON");
            Call(form, "ApplySavedProfile", JsonSerializer.Deserialize(json, profileType)!);
            Check(((IDictionary)Field(form, "_bindings")!).Contains(noseUp),
                "Keyboard binding loads from profile JSON");

            SetField(form, "_pitchTrim", 0d);
            var current = (HashSet<int>)Field(form, "_keyboardKeysDown")!;
            var previous = (HashSet<int>)Field(form, "_previousKeyboardKeysDown")!;
            var noControllers = new Dictionary<Guid, JoystickState>();
            current.Add((int)Keys.K);
            Call(form, "ProcessTrimBindings", noControllers);
            double step = (double)Field(form, "_pitchTrim")!;
            Check(step > 0, "Key press applies a trim step without a HOTAS device");
            previous.Add((int)Keys.K);
            Call(form, "ProcessTrimBindings", noControllers);
            Check((double)Field(form, "_pitchTrim")! == step,
                "Held key does not add another tap step");
            current.Clear();
            Call(form, "ProcessTrimBindings", noControllers);
            previous.Clear(); current.Add((int)Keys.K);
            Call(form, "ProcessTrimBindings", noControllers);
            Check((double)Field(form, "_pitchTrim")! == step * 2,
                "Second key press applies another trim step");
            current.Clear();
            Call(form, "ProcessTrimBindings", noControllers);
            previous.Clear(); current.Add((int)Keys.K);
            SetField(form, "_foreignChordSuppressed", true);
            Call(form, "ProcessTrimBindings", noControllers);
            Check((double)Field(form, "_pitchTrim")! == step * 3,
                "HOTAS game-chord guard does not block a keyboard binding");
            SetField(form, "_foreignChordSuppressed", false);

            // Store Trim and Flight Assistant must still reject an identical key.
            Call(form, "BeginBinding", store);
            Call(form, "Form1_KeyDown", null!, new KeyEventArgs(Keys.K));
            Check(((IDictionary)Field(form, "_bindings")!).Contains(store),
                "Store Trim can use a keyboard key");
            Console.WriteLine("Keyboard trim checks passed.");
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
