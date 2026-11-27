using FireworksAssignment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static partial class FireworksSceneBuilder
{
    static readonly Color Sky = new Color32(180, 212, 255, 255);
    static readonly Color Edge = new Color32(74, 123, 208, 255);
    static readonly Color Ink = new Color32(7, 20, 54, 217);
    static readonly Color Track = new Color32(38, 65, 111, 255);
    static readonly Color Ice = new Color32(163, 223, 255, 255);

    static RectTransform Rect(string name, Transform parent)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        return rect;
    }

    static RectTransform CanvasRoot(string name, Transform parent = null)
    {
        var root = Rect(name, parent);
        root.gameObject.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = root.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600, 900);
        scaler.matchWidthOrHeight = .25f;
        root.gameObject.AddComponent<GraphicRaycaster>();
        return root;
    }

    // Insets are measured inward from the four anchors.
    static void Fit(RectTransform r, float x0 = 0, float y0 = 0, float x1 = 1, float y1 = 1,
        float left = 0, float bottom = 0, float right = 0, float top = 0)
    {
        r.anchorMin = new Vector2(x0, y0);
        r.anchorMax = new Vector2(x1, y1);
        r.offsetMin = new Vector2(left, bottom);
        r.offsetMax = new Vector2(-right, -top);
    }

    static void Box(RectTransform r, float left, float top, float width, float height)
    {
        Fit(r, 0, 1, 0, 1, left, -top-height, -left-width, top);
    }

    static Image Fill(RectTransform r, Color color, bool hit = false)
    {
        var image = r.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = hit;
        return image;
    }

    static RectTransform Strip(Transform parent, string name, Color color)
    {
        var r = Rect(name, parent);
        Fill(r, color);
        return r;
    }

    static TMP_Text Label(Transform parent, string name, string value, float size, Color color,
        TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft)
    {
        var r = Rect(name, parent);
        Fit(r);
        var label = r.gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.fontSize = size;
        label.color = color;
        label.text = value;
        label.alignment = alignment;
        label.raycastTarget = false;
        label.richText = false;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        return label;
    }

    static Button Action(RectTransform r, string value, float size, bool floatOnHover = false)
    {
        var image = Fill(r, floatOnHover ? Color.clear : Track, true);
        var button = r.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var label = Label(r, "Label", value, size, Sky,
            floatOnHover ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center);
        if (floatOnHover)
        {
            button.transition = Selectable.Transition.None;
            var effect = r.gameObject.AddComponent<MenuButtonEffect>();
            effect.label = label;
            effect.glowPreset = glowPreset;
        }
        return button;
    }

    static void MakeMenu(PromptCatalog catalog)
    {
        var canvas = CanvasRoot("Main Menu");
        canvas.gameObject.AddComponent<CanvasGroup>();
        var controller = canvas.gameObject.AddComponent<MainMenuController>();
        var shade = Strip(canvas, "Left shade", new Color32(3, 12, 39, 195));
        Fit(shade, 0, 0, .54f, 1);
        shade.gameObject.AddComponent<MenuShade>();

        var stack = Rect("Title and menu", canvas);
        Fit(stack, .078f, .52f, .078f, .52f, 0, -240, -460, -240);
        var glint = Strip(stack, "Starlight", Ice);
        Box(glint, 1, 11, 12, 12);
        glint.localRotation = Quaternion.Euler(0, 0, 45);
        var mote = Strip(stack, "Starlight small", Sky);
        Box(mote, 18, 4, 4, 4);
        var eyebrow = Label(stack, "Title prefix", "나만의", 27, Sky);
        Box(eyebrow.rectTransform, 37, -3, 300, 41);
        var author = Label(stack, "Author", "60221296 한석민", 19, Sky);
        Box(author.rectTransform, 150, -3, 240, 41);
        var title = Label(stack, "Title", "불꽃놀이", 78, Color.white);
        Box(title.rectTransform, -4, 37, 452, 108);
        Box(Strip(stack, "Title rule", Edge), 2, 169, 280, 1);
        Box(Strip(stack, "Rule highlight", Ice), 2, 168, 39, 3);
        string[] names = { "불꽃놀이 시작하기", "설정", "프롬프트 보기", "나가기" };
        var buttons = new Button[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            var r = Rect(names[i], stack);
            Box(r, 1, 199 + 65 * i, 352, 54);
            buttons[i] = Action(r, names[i], 30, true);
        }
        controller.startButton = buttons[0];
        controller.settingsButton = buttons[1];
        controller.promptButton = buttons[2];
        controller.exitButton = buttons[3];
        var settings = Panel(canvas, "SettingsPanel", "설정");
        controller.settingsPanel = settings.gameObject;
        VolumeRow(settings, "배경음 (BGM)", 132, out controller.bgmSlider, out controller.bgmMute, out controller.bgmPercent);
        VolumeRow(settings, "효과음 (SFX)", 304, out controller.sfxSlider, out controller.sfxMute, out controller.sfxPercent);
        Fit(Strip(settings, "Divider", Track), 0, 1, 1, 1, 36, -275, 36, 274);
        settings.gameObject.SetActive(false);
        var prompts = Panel(canvas, "PromptViewerPanel", "프롬프트 보기");
        controller.promptPanel = prompts.gameObject;
        PromptPanel(prompts, catalog);
        prompts.gameObject.SetActive(false);

        var curtain = Rect("Transition", canvas);
        Fit(curtain);
        Fill(curtain, new Color32(4, 12, 32, 255), true);
        controller.fade = curtain.gameObject.AddComponent<CanvasGroup>();
        controller.fade.alpha = 0;
        controller.fade.blocksRaycasts = false;
    }

    static RectTransform Panel(Transform root, string name, string title)
    {
        var panel = Rect(name, root);
        Fit(panel, .43f, .5f, .956f, .5f, 0, -256, 0, -256);
        Fill(panel, Ink, true);
        Fit(Strip(panel, "Top edge", Edge), 0, 1, 1, 1, 0, -1);
        Fit(Strip(panel, "Bottom edge", Edge), 0, 0, 1, 0, 0, 0, 0, -1);
        Fit(Strip(panel, "Left edge", Edge), 0, 0, 0, 1, 0, 0, -1);
        Fit(Strip(panel, "Right edge", Edge), 1, 0, 1, 1, -1);
        Box(Strip(panel, "Header accent", Ice), 36, 32, 28, 3);
        Box(Label(panel, "Heading", title, 37, Color.white).rectTransform, 36, 45, 390, 54);
        return panel;
    }

    static void VolumeRow(RectTransform panel, string name, int top, out Slider slider, out Toggle mute, out TMP_Text percent)
    {
        var row = Rect(name, panel);
        Fit(row, 0, 1, 1, 1, 36, -top-126, 36, top);
        Box(Label(row, "Channel", name, 25, Color.white).rectTransform, 0, 0, 250, 40);
        percent = Label(row, "Volume", "80%", 23, Ice, TextAlignmentOptions.MidlineRight);
        Fit(percent.rectTransform, 1, 1, 1, 1, -105, -40, 0, 0);
        var rail = Rect("Volume slider", row);
        Fit(rail, 0, 1, 1, 1, 0, -81, 0, 44);
        Fill(rail, Color.clear, true);
        slider = rail.gameObject.AddComponent<Slider>();
        Fit(Strip(rail, "Track", Track), 0, .5f, 1, .5f, 8, -3, 8, -3);
        var area = Rect("Range", rail);
        Fit(area, 0, .5f, 1, .5f, 8, -3, 8, -3);
        slider.fillRect = Strip(area, "Fill", Edge);
        Fit(slider.fillRect);
        var handles = Rect("Handle travel", rail);
        Fit(handles, 0, .5f, 1, .5f, 8, -11, 8, -11);
        var handle = Strip(handles, "Handle", Ice);
        Fit(handle, 0, 0, 0, 1, -7, 0, -7, 0);
        slider.handleRect = handle;
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.value = .8f;
        var toggle = Rect("Mute", row);
        Box(toggle, 0, 85, 133, 37);
        Fill(toggle, Color.clear, true);
        var box = Strip(toggle, "Checkbox", Edge);
        Box(box, 0, 7, 23, 23);
        Fit(Strip(box, "Inset", Ink), 0, 0, 1, 1, 2, 2, 2, 2);
        var mark = Strip(box, "Checked", Ice);
        Fit(mark, 0, 0, 1, 1, 6, 6, 6, 6);
        Box(Label(toggle, "Label", "음소거", 20, Sky).rectTransform, 38, 0, 90, 37);
        mute = toggle.gameObject.AddComponent<Toggle>();
        mute.targetGraphic = box.GetComponent<Image>();
        mute.graphic = mark.GetComponent<Image>();
        mute.isOn = false;
    }

    static RectTransform Viewport(RectTransform scroll, float right, float bottom)
    {
        var view = Rect("Viewport", scroll);
        Fit(view, 0, 0, 1, 1, 0, bottom, right, 0);
        view.gameObject.AddComponent<RectMask2D>();
        Fill(view, Color.clear, true);
        return view;
    }

    static Scrollbar Bar(RectTransform parent, bool vertical)
    {
        var bar = Rect(vertical ? "VerticalScrollbar" : "Tab scrollbar", parent);
        if (vertical) Fit(bar, 1, 0, 1, 1, -10, 0, 0, 0);
        else Fit(bar, 0, 0, 1, 0, 0, 0, 0, -7);
        Fill(bar, Track, true);
        var handle = Strip(bar, "Thumb", Edge);
        Fit(handle);
        var control = bar.gameObject.AddComponent<Scrollbar>();
        control.handleRect = handle;
        control.targetGraphic = handle.GetComponent<Image>();
        control.direction = vertical ? Scrollbar.Direction.BottomToTop : Scrollbar.Direction.LeftToRight;
        return control;
    }

    static void PromptPanel(RectTransform panel, PromptCatalog catalog)
    {
        var viewer = panel.gameObject.AddComponent<PromptViewerController>();
        viewer.catalog = catalog;
        var tabs = Rect("Titles", panel);
        Fit(tabs, 0, 1, 1, 1, 36, -180, 36, 115);
        var tabScroll = tabs.gameObject.AddComponent<ScrollRect>();
        tabScroll.vertical = false;
        tabScroll.movementType = ScrollRect.MovementType.Clamped;
        tabScroll.scrollSensitivity = 30;
        tabScroll.viewport = Viewport(tabs, 0, 14);
        tabScroll.content = Rect("Tabs", tabScroll.viewport);
        Fit(tabScroll.content, 0, 0, 0, 1);
        tabScroll.content.pivot = new Vector2(0, .5f);
        var layout = tabScroll.content.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.spacing = 9;
        var fitter = tabScroll.content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        tabScroll.horizontalScrollbar = Bar(tabs, false);
        var template = Rect("Title template", tabScroll.content);
        viewer.tabTemplate = Action(template, "", 19);
        template.gameObject.AddComponent<LayoutElement>();
        template.gameObject.SetActive(false);

        var reader = Rect("Prompt body", panel);
        Fit(reader, 0, 0, 1, 1, 36, 34, 36, 207);
        var scroll = reader.gameObject.AddComponent<ScrollRect>();
        viewer.bodyScroll = scroll;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 32;
        scroll.viewport = Viewport(reader, 24, 0);
        viewer.body = Label(scroll.viewport, "Full prompt", "", 23, Sky, TextAlignmentOptions.TopLeft);
        viewer.body.textWrappingMode = TextWrappingModes.Normal;
        viewer.body.lineSpacing = 13;
        scroll.content = viewer.body.rectTransform;
        scroll.content.pivot = new Vector2(.5f, 1);
        Fit(scroll.content, 0, 1, 1, 1);
        scroll.content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.verticalScrollbar = Bar(reader, true);
    }
}
