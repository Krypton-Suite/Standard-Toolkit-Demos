#region BSD License
/*
 * 
 * Original BSD 3-Clause License (https://github.com/ComponentFactory/Krypton/blob/master/LICENSE)
 *  © Component Factory Pty Ltd, 2006 - 2016, (Version 4.5.0.0) All rights reserved.
 * 
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner(aka Wagnerp) & Simon Coghlan(aka Smurf-IV), et al. 2017 - 2024. All rights reserved. 
 *  
 */
#endregion

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

using Krypton.Toolkit;

namespace KryptonFormExamples;

public partial class Form1 : KryptonCaptionForm
{
    public Form1()
    {
        InitializeComponent();
        //ButtonSpecClose.Enabled = false;
        ButtonSpecClose.ToolTipShadow = false;
    }

    private void kryptonCheckSetPalettes_CheckedButtonChanged(object sender, EventArgs e)
    {
        // Recalc the non client size to reflect new border style
        RecalcNonClient();

        kryptonManager.GlobalPaletteMode = kryptonCheckSetPalettes.CheckedIndex switch {
            0 => PaletteMode.Microsoft365Blue,
            1 => PaletteMode.ProfessionalSystem,
            2 => PaletteMode.Office2007Black,
            3 => PaletteMode.Office2007Silver,
            4 => PaletteMode.Office2007Blue,
            5 => PaletteMode.ProfessionalOffice2003,
            6 => PaletteMode.SparkleBlue,
            7 => PaletteMode.SparkleOrange,
            8 => PaletteMode.Office2010Black,
            9 => PaletteMode.Office2010Silver,
            10 => PaletteMode.Office2010Blue,
            _ => kryptonManager.GlobalPaletteMode
        };
    }

    private void kryptonCheckSetStyles_CheckedButtonChanged(object sender, EventArgs e)
    {
        FormBorderStyle = kryptonCheckSetStyles.CheckedIndex switch {
            0 => FormBorderStyle.Sizable,
            1 => FormBorderStyle.FixedToolWindow,
            2 => FormBorderStyle.SizableToolWindow,
            3 => FormBorderStyle.FixedDialog,
            4 => FormBorderStyle.Fixed3D,
            5 => FormBorderStyle.FixedSingle,
            6 => FormBorderStyle.None,
            _ => FormBorderStyle
        };

        // Recalc the non client size to reflect new border style
        RecalcNonClient();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        // Set correct initial checked button
        if (KryptonManager.CurrentGlobalPalette == KryptonManager.PaletteOffice2007Black)
        {
            kryptonCheckSetPalettes.CheckedIndex = 1;
        }

        // CaptionTextBox for a single editor. Prefer KryptonFormCaptionItems for several controls.
        KryptonTextBox captionTextBox = new KryptonTextBox
        {
            Width = 180
        };
        captionTextBox.CueHint.CueHintText = "Caption";
        KryptonButton captionButton = new KryptonButton
        {
            Text = "Caption",
            AutoSize = true
        };
       
        /*
         * KryptonFormCaptionItems captionItems = new KryptonFormCaptionItems
         
        {
            OwnerForm = this
        };
        captionItems.Items.Add(new KryptonFormCaptionItem(captionButton, FormCaptionTextBoxEdge.Left));
        captionItems.Items.Add(new KryptonFormCaptionItem(captionTextBox, FormCaptionTextBoxEdge.Right));
        captionItems.Apply();
        var swap = new System.Windows.Forms.ToolStripButton("Button edge: Left");
        swap.Click += (_, __) =>
        {
            KryptonFormCaptionItem? buttonItem = null;
            foreach (KryptonFormCaptionItem item in captionItems.Items)
            {
                if (ReferenceEquals(item.Control, captionButton))
                {
                    buttonItem = item;
                    break;
                }
            }

            if (buttonItem == null)
            {
                return;
            }

            FormCaptionTextBoxEdge next = buttonItem.Edge == FormCaptionTextBoxEdge.Left
                ? FormCaptionTextBoxEdge.Center
                : buttonItem.Edge == FormCaptionTextBoxEdge.Center
                    ? FormCaptionTextBoxEdge.Right
                    : FormCaptionTextBoxEdge.Left;
            buttonItem.Edge = next;
            swap.Text = "Button edge: " + next;
        };
        toolStrip1.Items.Add(swap);
        toolStripStatusLabel1.Text = "KryptonFormCaptionItems hosts the button on the left and the text box on the right. The toolbar cycles the button edge.";

        // Setup the property grid to edit this form
        propertyGrid.SelectedObject = new KryptonFormProxy(this);
        */
    }

    private void btnUseThemeWidths_Click(object sender, EventArgs e) => UseThemeFormChromeBorderWidth = btnUseThemeWidths.Checked;

    private void kbtnUseKryptonColorsOnForm_Click(object sender, EventArgs e)
    {
        // Issue #4685: sync Form/internal-panel BackColor to PanelStyle (on) or SystemColors.Control (off).
        KryptonManager.UseKryptonColorsOnForm = kbtnUseKryptonColorsOnForm.Checked;
        toolStripStatusLabel1.Text = KryptonManager.UseKryptonColorsOnForm
            ? $"UseKryptonColorsOnForm: {PanelStyle}"
            : "UseKryptonColorsOnForm: SystemColors.Control";
    }
}

public class KryptonFormProxy
{
    private KryptonCaptionForm _form;

    public KryptonFormProxy(KryptonCaptionForm form) => _form = form;

    [Category("Appearance")]
    [Description("The text associated with the control.")]
    [DefaultValue("")]
    public string Text
    {
        get => _form.Text;
        set => _form.Text = value;
    }

    [Category("Appearance")]
    [Description("The extra text associated with the control.")]
    [DefaultValue("")]
    public string? TextExtra
    {
        get => _form.TextExtra;
        set => _form.TextExtra = value;
    }

    [Category("Appearance")]
    [Description("The icon associated with the control.")]
    [DefaultValue(null)]
    public Icon? Icon
    {
        get => _form.Icon;
        set => _form.Icon = value;
    }

    /*
    [Category("Visuals")]
    [Description("Edge of the caption used by the caption text box.")]
    [DefaultValue(FormCaptionTextBoxEdge.Right)]
    public FormCaptionTextBoxEdge CaptionTextBoxEdge
    {
        get => _form.CaptionTextBoxEdge;
        set => _form.CaptionTextBoxEdge = value;
    }
    */

    [Category("Visuals")]
    [Description("Should custom chrome be allowed for this KryptonForm instance.")]
    [DefaultValue(true)]
    public bool UseThemeFormChromeBorderWidth
    {
        get => _form.UseThemeFormChromeBorderWidth;
        set => _form.UseThemeFormChromeBorderWidth = value;
    }

    [Category("Visuals")]
    [Description("Should the form status strip be considered for merging into chrome.")]
    [DefaultValue(true)]
    public bool AllowStatusStripMerge
    {
        get => _form.AllowStatusStripMerge;
        set => _form.AllowStatusStripMerge = value;
    }

    [Category("Visuals")]
    [Description("Header style for a main form.")]
    [DefaultValue(HeaderStyle.Form)]
    public HeaderStyle HeaderStyle
    {
        get => _form.HeaderStyle;
        set => _form.HeaderStyle = value;
    }
    [Category(@"Visuals")]
    [Description(@"The Form Title position, relative to available space")]
    [RefreshProperties(RefreshProperties.All)]
    [DefaultValue(PaletteRelativeAlign.Near)]
    public PaletteRelativeAlign FormTitleAlign
    {
        get => _form.FormTitleAlign;
        set => _form.FormTitleAlign = value;
    }


    [Category("Visuals")]
    [Description("Chrome group border style.")]
    [DefaultValue(PaletteBorderStyle.FormMain)]
    public PaletteBorderStyle GroupBorderStyle
    {
        get => _form.GroupBorderStyle;
        set => _form.GroupBorderStyle = value;
    }

    [Category("Visuals")]
    [Description("Chrome group background style.")]
    [DefaultValue(PaletteBackStyle.FormMain)]
    public PaletteBackStyle GroupBackStyle
    {
        get => _form.GroupBackStyle;
        set => _form.GroupBackStyle = value;
    }

    [Category("Visuals")]
    [Description("Overrides for defining common form appearance that other states can override.")]
    public PaletteFormRedirect StateCommon => _form.StateCommon!;

    [Category("Visuals")]
    [Description("Overrides for defining inactive form appearance.")]
    public PaletteForm StateInactive => _form.StateInactive;

    [Category("Visuals")]
    [Description("Overrides for defining active form appearance.")]
    public PaletteForm StateActive => _form.StateActive;

    [Category("Visuals")]
    [Description("Collection of button specifications.")]
    public KryptonForm.FormButtonSpecCollection ButtonSpecs => _form.ButtonSpecs;

    [Category("Window Style")]
    [DefaultValue(true)]
    public bool ControlBox
    {
        get => _form.ControlBox;
        set => _form.ControlBox = value;
    }

    [Category("Window Style")]
    [DefaultValue(true)]
    public bool MaximizeBox
    {
        get => _form.MaximizeBox;
        set => _form.MaximizeBox = value;
    }

    [Category("Window Style")]
    [DefaultValue(true)]
    public bool MinimizeBox
    {
        get => _form.MinimizeBox;
        set => _form.MinimizeBox = value;
    }

    [Category("Window Style")]
    [DefaultValue(true)]
    public bool ShowIcon
    {
        get => _form.ShowIcon;
        set => _form.ShowIcon = value;
    }

    [Category("Visuals")]
    [Description("When true, form client BackColor tracks PanelStyle; when false, SystemColors.Control (issue #4685).")]
    [DefaultValue(true)]
    public bool UseKryptonColorsOnForm
    {
        get => KryptonManager.UseKryptonColorsOnForm;
        set => KryptonManager.UseKryptonColorsOnForm = value;
    }

    [Category("Visuals")]
    [Description("Global default client panel style for KryptonForm instances (issue #4685).")]
    [DefaultValue(PaletteBackStyle.PanelClient)]
    public PaletteBackStyle GlobalPanelStyle
    {
        get => KryptonManager.PanelStyle;
        set => KryptonManager.PanelStyle = value;
    }

    [Category("Visuals")]
    [Description("Form client panel style. Inherits GlobalPanelStyle until set; Reset clears the override (issue #4685).")]
    [DefaultValue(PaletteBackStyle.PanelClient)]
    public PaletteBackStyle PanelStyle
    {
        get => _form.PanelStyle;
        set => _form.PanelStyle = value;
    }

    [Category("Visuals")]
    [Description("Global default MDI client panel style for KryptonForm instances (issue #4685).")]
    [DefaultValue(PaletteBackStyle.PanelAlternate)]
    public PaletteBackStyle GlobalMdiPanelStyle
    {
        get => KryptonManager.MdiPanelStyle;
        set => KryptonManager.MdiPanelStyle = value;
    }

    [Category("Visuals")]
    [Description("Form MDI client panel style. Inherits GlobalMdiPanelStyle until set; Reset clears the override (issue #4685).")]
    [DefaultValue(PaletteBackStyle.PanelAlternate)]
    public PaletteBackStyle MdiPanelStyle
    {
        get => _form.MdiPanelStyle;
        set => _form.MdiPanelStyle = value;
    }
    
}
