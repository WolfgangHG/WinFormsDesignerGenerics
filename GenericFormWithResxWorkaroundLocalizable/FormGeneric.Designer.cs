namespace GenericFormWithResxWorkaroundLocalizable
{
  partial class FormGeneric<TClass>
  //partial class FormGeneric
  {
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      //System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGeneric));
      System.ComponentModel.ComponentResourceManager resources = new GenericsIgnoringComponentResourceManager(typeof(FormGeneric<TClass>));
      this.textBoxItem = new TextBox();
      this.labelItem = new Label();
      this.pictureBox = new PictureBox();
      ((System.ComponentModel.ISupportInitialize)this.pictureBox).BeginInit();
      this.SuspendLayout();
      // 
      // textBoxItem
      // 
      resources.ApplyResources(this.textBoxItem, "textBoxItem");
      this.textBoxItem.Name = "textBoxItem";
      this.textBoxItem.ReadOnly = true;
      // 
      // labelItem
      // 
      resources.ApplyResources(this.labelItem, "labelItem");
      this.labelItem.Name = "labelItem";
      // 
      // pictureBox
      // 
      resources.ApplyResources(this.pictureBox, "pictureBox");
      this.pictureBox.Name = "pictureBox";
      this.pictureBox.TabStop = false;
      // 
      // FormGeneric
      // 
      resources.ApplyResources(this, "$this");
      this.AutoScaleMode = AutoScaleMode.Font;
      this.Controls.Add(this.pictureBox);
      this.Controls.Add(this.textBoxItem);
      this.Controls.Add(this.labelItem);
      this.Name = "FormGeneric";
      ((System.ComponentModel.ISupportInitialize)this.pictureBox).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    #endregion

    private TextBox textBoxItem;
    private Label labelItem;
    private PictureBox pictureBox;
  }
}
