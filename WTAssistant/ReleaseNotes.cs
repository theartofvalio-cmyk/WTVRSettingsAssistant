namespace WTVRSettingsAssistant;

internal static class ReleaseNotes
{
    public const string Version = "2.0.16";
    public const string Features =
        "• Removed telemetry-driven Flight Assistant and external Virtual Trim controls. " +
        "Old trim bindings and saved offsets no longer change flight output.\n\n" +
        "• Physical HOTAS axes, inversion, response curves, and aircraft profiles remain available. " +
        "Use War Thunder's own trim bindings where the aircraft supports them.";

    private static readonly IReadOnlyDictionary<string, string> Translations = new Dictionary<string, string>
    {
        ["bg"] = "• Действията за трим във VTrim вече могат да се задават на клавиши, както и на HOTAS бутони. Клавишите работят при активен War Thunder и се запазват в профилите.",
        ["es"] = "• Las acciones de trim de VTrim ahora se pueden asignar a teclas además de botones HOTAS. Funcionan con War Thunder en primer plano y se guardan en los perfiles.",
        ["de"] = "• VTrim-Trimmaktionen lassen sich jetzt neben HOTAS-Tasten auch Tastaturtasten zuweisen. Sie funktionieren bei aktivem War Thunder und bleiben in Profilen gespeichert.",
        ["fr"] = "• Les actions de trim VTrim peuvent désormais être attribuées aux touches du clavier ainsi qu'aux boutons HOTAS. Elles fonctionnent quand War Thunder est actif et sont enregistrées dans les profils.",
        ["pt"] = "• As ações de trim do VTrim podem agora ser atribuídas a teclas, além de botões HOTAS. Funcionam com o War Thunder em primeiro plano e ficam guardadas nos perfis.",
        ["pl"] = "• Akcje trymowania VTrim można teraz przypisać do klawiszy oraz przycisków HOTAS. Działają, gdy War Thunder jest aktywny, i są zapisywane w profilach.",
        ["ru"] = "• Действия триммирования VTrim теперь можно назначать на клавиши и кнопки HOTAS. Клавиши работают при активном War Thunder и сохраняются в профилях.",
        ["uk"] = "• Дії тримування VTrim тепер можна призначати на клавіші та кнопки HOTAS. Клавіші працюють за активного War Thunder і зберігаються в профілях.",
        ["tr"] = "• VTrim trim eylemleri artık HOTAS düğmelerinin yanı sıra klavye tuşlarına da atanabilir. War Thunder odaktayken çalışır ve profillerde saklanır.",
        ["el"] = "• Οι ενέργειες trim του VTrim μπορούν πλέον να αντιστοιχιστούν σε πλήκτρα και κουμπιά HOTAS. Λειτουργούν όταν το War Thunder είναι ενεργό και αποθηκεύονται στα προφίλ.",
        ["ro"] = "• Acțiunile de trim VTrim pot fi atribuite acum tastelor și butoanelor HOTAS. Funcționează când War Thunder este activ și se salvează în profiluri.",
        ["he"] = "• כעת אפשר לשייך פעולות קיזוז של VTrim למקשי מקלדת וגם לכפתורי HOTAS. המקשים פועלים כאשר War Thunder פעיל ונשמרים בפרופילים.",
        ["zh-Hans"] = "• VTrim 配平操作现在可绑定键盘按键，也可绑定 HOTAS 按钮。键盘绑定在 War Thunder 位于前台时生效，并保存在配置文件中。"
    };

    public static string ForLanguage(string languageCode) =>
        Features;
}
