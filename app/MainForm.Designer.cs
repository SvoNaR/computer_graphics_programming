namespace project_PRI122_Smirnov
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AnT = new Tao.Platform.Windows.SimpleOpenGlControl();
            this.главноеМенюMenuStrip = new System.Windows.Forms.MenuStrip();
            this.программаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.полноэкранныйРежимToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.проекцияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ортогональнаяПроекцияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.перспективнаяПроекцияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.камераToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.свободныйПолётToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сценаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._3DПлощадка1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.криваяДракона2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.растрИРазмытие3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.разделительСценыToolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.размытиеРастраToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.размытиеРадиусSeparatorToolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.размытиеРадиус1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.размытиеРадиус2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.размытиеРадиус4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.справкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.управлениеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оПрограммеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.renderTimer = new System.Windows.Forms.Timer(this.components);
            this.statusStripLabel = new System.Windows.Forms.Label();
            this.эффектыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.полётВороныToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.тени3DToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.анимации3DToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.эффектыРазмытие3DТекстурSeparatorToolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.обРазмытиеТекстур3DToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.объектыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.освещениеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обМальчикПоворотВлевоToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обМальчикПоворотВправоToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обМальчикМасштабМинусToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обМальчикМасштабПлюсToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обМальчикКомбоToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обРазделитель1ToolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.обВоронаПоворотВлевоToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обВоронаПоворотВправоToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обВоронаМасштабМинусToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обВоронаМасштабПлюсToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обВоронаКомбоToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обРазделитель2ToolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.обСбросТрансформацийToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обСветЯрчеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обСветТемнееToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.обСбросСветаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.главноеМенюMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // AnT
            // 
            this.AnT.AccumBits = ((byte)(0));
            this.AnT.AutoCheckErrors = false;
            this.AnT.AutoFinish = false;
            this.AnT.AutoMakeCurrent = true;
            this.AnT.AutoSwapBuffers = false;
            this.AnT.BackColor = System.Drawing.Color.Black;
            this.AnT.ColorBits = ((byte)(32));
            this.AnT.DepthBits = ((byte)(16));
            this.AnT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AnT.Location = new System.Drawing.Point(0, 24);
            this.AnT.Name = "AnT";
            this.AnT.Size = new System.Drawing.Size(984, 514);
            this.AnT.StencilBits = ((byte)(8));
            this.AnT.TabIndex = 0;
            this.AnT.MouseDown += new System.Windows.Forms.MouseEventHandler(this.AnT_MouseDown);
            this.AnT.MouseMove += new System.Windows.Forms.MouseEventHandler(this.AnT_MouseMove);
            this.AnT.MouseUp += new System.Windows.Forms.MouseEventHandler(this.AnT_MouseUp);
            this.AnT.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.AnT_MouseWheel);
            // 
            // главноеМенюMenuStrip
            // 
            this.главноеМенюMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.программаToolStripMenuItem,
            this.сценаToolStripMenuItem,
            this.проекцияToolStripMenuItem,
            this.эффектыToolStripMenuItem,
            this.камераToolStripMenuItem,
            this.объектыToolStripMenuItem,
            this.освещениеToolStripMenuItem,
            this.справкаToolStripMenuItem});
            this.главноеМенюMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.главноеМенюMenuStrip.Name = "главноеМенюMenuStrip";
            this.главноеМенюMenuStrip.Size = new System.Drawing.Size(984, 24);
            this.главноеМенюMenuStrip.TabIndex = 1;
            this.главноеМенюMenuStrip.Text = "главноеМенюMenuStrip";
            // 
            // программаToolStripMenuItem
            // 
            this.программаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.выходToolStripMenuItem,
            this.полноэкранныйРежимToolStripMenuItem});
            this.программаToolStripMenuItem.Name = "программаToolStripMenuItem";
            this.программаToolStripMenuItem.Size = new System.Drawing.Size(84, 20);
            this.программаToolStripMenuItem.Text = "Программа";
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.выходToolStripMenuItem.Text = "Выход (Esc)";
            this.выходToolStripMenuItem.Click += new System.EventHandler(this.выходToolStripMenuItem_Click);
            // 
            // полноэкранныйРежимToolStripMenuItem
            // 
            this.полноэкранныйРежимToolStripMenuItem.CheckOnClick = true;
            this.полноэкранныйРежимToolStripMenuItem.Name = "полноэкранныйРежимToolStripMenuItem";
            this.полноэкранныйРежимToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.полноэкранныйРежимToolStripMenuItem.Text = "Полноэкранный режим вкл/выкл (F11)";
            this.полноэкранныйРежимToolStripMenuItem.Click += new System.EventHandler(this.полноэкранныйРежимToolStripMenuItem_Click);
            // 
            // проекцияToolStripMenuItem
            // 
            this.проекцияToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ортогональнаяПроекцияToolStripMenuItem,
            this.перспективнаяПроекцияToolStripMenuItem});
            this.проекцияToolStripMenuItem.Name = "проекцияToolStripMenuItem";
            this.проекцияToolStripMenuItem.Size = new System.Drawing.Size(74, 20);
            this.проекцияToolStripMenuItem.Text = "Проекция";
            // 
            // ортогональнаяПроекцияToolStripMenuItem
            // 
            this.ортогональнаяПроекцияToolStripMenuItem.Name = "ортогональнаяПроекцияToolStripMenuItem";
            this.ортогональнаяПроекцияToolStripMenuItem.Size = new System.Drawing.Size(235, 22);
            this.ортогональнаяПроекцияToolStripMenuItem.Text = "Ортогональная проекция (O)";
            this.ортогональнаяПроекцияToolStripMenuItem.Click += new System.EventHandler(this.ортогональнаяПроекцияToolStripMenuItem_Click);
            // 
            // перспективнаяПроекцияToolStripMenuItem
            // 
            this.перспективнаяПроекцияToolStripMenuItem.Checked = true;
            this.перспективнаяПроекцияToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.перспективнаяПроекцияToolStripMenuItem.Name = "перспективнаяПроекцияToolStripMenuItem";
            this.перспективнаяПроекцияToolStripMenuItem.Size = new System.Drawing.Size(235, 22);
            this.перспективнаяПроекцияToolStripMenuItem.Text = "Перспективная проекция (P)";
            this.перспективнаяПроекцияToolStripMenuItem.Click += new System.EventHandler(this.перспективнаяПроекцияToolStripMenuItem_Click);
            // 
            // камераToolStripMenuItem
            // 
            this.камераToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.свободныйПолётToolStripMenuItem});
            this.камераToolStripMenuItem.Name = "камераToolStripMenuItem";
            this.камераToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.камераToolStripMenuItem.Text = "Камера";
            // 
            // свободныйПолётToolStripMenuItem
            // 
            this.свободныйПолётToolStripMenuItem.Checked = true;
            this.свободныйПолётToolStripMenuItem.CheckOnClick = true;
            this.свободныйПолётToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.свободныйПолётToolStripMenuItem.Name = "свободныйПолётToolStripMenuItem";
            this.свободныйПолётToolStripMenuItem.Size = new System.Drawing.Size(238, 22);
            this.свободныйПолётToolStripMenuItem.Text = "Свободный полёт вкл/выкл (C)";
            this.свободныйПолётToolStripMenuItem.Click += new System.EventHandler(this.свободныйПолётToolStripMenuItem_Click);
            // 
            // сценаToolStripMenuItem
            // 
            this.сценаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._3DПлощадка1ToolStripMenuItem,
            this.криваяДракона2ToolStripMenuItem,
            this.растрИРазмытие3ToolStripMenuItem});
            this.сценаToolStripMenuItem.Name = "сценаToolStripMenuItem";
            this.сценаToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.сценаToolStripMenuItem.Text = "Сцена";
            // 
            // _3DПлощадка1ToolStripMenuItem
            // 
            this._3DПлощадка1ToolStripMenuItem.Checked = true;
            this._3DПлощадка1ToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this._3DПлощадка1ToolStripMenuItem.Name = "_3DПлощадка1ToolStripMenuItem";
            this._3DПлощадка1ToolStripMenuItem.Size = new System.Drawing.Size(290, 22);
            this._3DПлощадка1ToolStripMenuItem.Text = "3D сцена (1)";
            this._3DПлощадка1ToolStripMenuItem.Click += new System.EventHandler(this._3DПлощадка1ToolStripMenuItem_Click);
            // 
            // криваяДракона2ToolStripMenuItem
            // 
            this.криваяДракона2ToolStripMenuItem.Name = "криваяДракона2ToolStripMenuItem";
            this.криваяДракона2ToolStripMenuItem.Size = new System.Drawing.Size(290, 22);
            this.криваяДракона2ToolStripMenuItem.Text = "2D сцена (векторная) (2)";
            this.криваяДракона2ToolStripMenuItem.Click += new System.EventHandler(this.криваяДракона2ToolStripMenuItem_Click);
            // 
            // растрИРазмытие3ToolStripMenuItem
            // 
            this.растрИРазмытие3ToolStripMenuItem.Name = "растрИРазмытие3ToolStripMenuItem";
            this.растрИРазмытие3ToolStripMenuItem.Size = new System.Drawing.Size(290, 22);
            this.растрИРазмытие3ToolStripMenuItem.Text = "2D сцена (растровая) (3)";
            this.растрИРазмытие3ToolStripMenuItem.Click += new System.EventHandler(this.растрИРазмытие3ToolStripMenuItem_Click);
            // 
            // разделительСценыToolStripSeparator
            // 
            this.разделительСценыToolStripSeparator.Name = "разделительСценыToolStripSeparator";
            this.разделительСценыToolStripSeparator.Size = new System.Drawing.Size(317, 6);
            // 
            // размытиеРастраToolStripMenuItem
            // 
            this.размытиеРастраToolStripMenuItem.CheckOnClick = true;
            this.размытиеРастраToolStripMenuItem.Name = "размытиеРастраToolStripMenuItem";
            this.размытиеРастраToolStripMenuItem.Size = new System.Drawing.Size(320, 22);
            this.размытиеРастраToolStripMenuItem.Text = "Размытие вкл/выкл (B)";
            this.размытиеРастраToolStripMenuItem.Click += new System.EventHandler(this.размытиеРастраToolStripMenuItem_Click);
            // 
            // размытиеРадиусSeparatorToolStripSeparator
            // 
            this.размытиеРадиусSeparatorToolStripSeparator.Name = "размытиеРадиусSeparatorToolStripSeparator";
            this.размытиеРадиусSeparatorToolStripSeparator.Size = new System.Drawing.Size(317, 6);
            // 
            // размытиеРадиус1ToolStripMenuItem
            // 
            this.размытиеРадиус1ToolStripMenuItem.Name = "размытиеРадиус1ToolStripMenuItem";
            this.размытиеРадиус1ToolStripMenuItem.Size = new System.Drawing.Size(320, 22);
            this.размытиеРадиус1ToolStripMenuItem.Text = "Сила размытия: радиус 1";
            this.размытиеРадиус1ToolStripMenuItem.Click += new System.EventHandler(this.размытиеРадиус1ToolStripMenuItem_Click);
            // 
            // размытиеРадиус2ToolStripMenuItem
            // 
            this.размытиеРадиус2ToolStripMenuItem.Checked = true;
            this.размытиеРадиус2ToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.размытиеРадиус2ToolStripMenuItem.Name = "размытиеРадиус2ToolStripMenuItem";
            this.размытиеРадиус2ToolStripMenuItem.Size = new System.Drawing.Size(320, 22);
            this.размытиеРадиус2ToolStripMenuItem.Text = "Сила размытия: радиус 2";
            this.размытиеРадиус2ToolStripMenuItem.Click += new System.EventHandler(this.размытиеРадиус2ToolStripMenuItem_Click);
            // 
            // размытиеРадиус4ToolStripMenuItem
            // 
            this.размытиеРадиус4ToolStripMenuItem.Name = "размытиеРадиус4ToolStripMenuItem";
            this.размытиеРадиус4ToolStripMenuItem.Size = new System.Drawing.Size(320, 22);
            this.размытиеРадиус4ToolStripMenuItem.Text = "Сила размытия: радиус 4";
            this.размытиеРадиус4ToolStripMenuItem.Click += new System.EventHandler(this.размытиеРадиус4ToolStripMenuItem_Click);
            // 
            // справкаToolStripMenuItem
            // 
            this.справкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.управлениеToolStripMenuItem,
            this.оПрограммеToolStripMenuItem});
            this.справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            this.справкаToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.справкаToolStripMenuItem.Text = "Справка";
            // 
            // управлениеToolStripMenuItem
            // 
            this.управлениеToolStripMenuItem.Name = "управлениеToolStripMenuItem";
            this.управлениеToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.управлениеToolStripMenuItem.Text = "Управление (F1)";
            this.управлениеToolStripMenuItem.Click += new System.EventHandler(this.управлениеToolStripMenuItem_Click);
            // 
            // оПрограммеToolStripMenuItem
            // 
            this.оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            this.оПрограммеToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.оПрограммеToolStripMenuItem.Text = "О программе (F2)";
            this.оПрограммеToolStripMenuItem.Click += new System.EventHandler(this.оПрограммеToolStripMenuItem_Click);
            // 
            // renderTimer
            // 
            this.renderTimer.Interval = 16;
            this.renderTimer.Tick += new System.EventHandler(this.renderTimer_Tick);
            // 
            // statusStripLabel
            // 
            this.statusStripLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusStripLabel.Location = new System.Drawing.Point(0, 538);
            this.statusStripLabel.Name = "statusStripLabel";
            this.statusStripLabel.Size = new System.Drawing.Size(984, 22);
            this.statusStripLabel.TabIndex = 2;
            this.statusStripLabel.Text = "FPS";
            this.statusStripLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // эффектыToolStripMenuItem
            // 
            this.эффектыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.полётВороныToolStripMenuItem,
            this.тени3DToolStripMenuItem,
            this.анимации3DToolStripMenuItem,
            this.разделительСценыToolStripSeparator,
            this.размытиеРастраToolStripMenuItem,
            this.размытиеРадиусSeparatorToolStripSeparator,
            this.размытиеРадиус1ToolStripMenuItem,
            this.размытиеРадиус2ToolStripMenuItem,
            this.размытиеРадиус4ToolStripMenuItem,
            this.эффектыРазмытие3DТекстурSeparatorToolStripSeparator,
            this.обРазмытиеТекстур3DToolStripMenuItem});
            this.эффектыToolStripMenuItem.Name = "эффектыToolStripMenuItem";
            this.эффектыToolStripMenuItem.Size = new System.Drawing.Size(70, 20);
            this.эффектыToolStripMenuItem.Text = "Эффекты";
            // 
            // полётВороныToolStripMenuItem
            // 
            this.полётВороныToolStripMenuItem.CheckOnClick = true;
            this.полётВороныToolStripMenuItem.Name = "полётВороныToolStripMenuItem";
            this.полётВороныToolStripMenuItem.Size = new System.Drawing.Size(320, 22);
            this.полётВороныToolStripMenuItem.Text = "Полёт вороны вкл/выкл (V)";
            this.полётВороныToolStripMenuItem.Click += new System.EventHandler(this.полётВороныToolStripMenuItem_Click);
            // 
            // тени3DToolStripMenuItem
            // 
            this.тени3DToolStripMenuItem.Checked = true;
            this.тени3DToolStripMenuItem.CheckOnClick = true;
            this.тени3DToolStripMenuItem.Name = "тени3DToolStripMenuItem";
            this.тени3DToolStripMenuItem.Size = new System.Drawing.Size(320, 22);
            this.тени3DToolStripMenuItem.Text = "Тени вкл/выкл (T)";
            this.тени3DToolStripMenuItem.Click += new System.EventHandler(this.тени3DToolStripMenuItem_Click);
            // 
            // анимации3DToolStripMenuItem
            // 
            this.анимации3DToolStripMenuItem.Checked = true;
            this.анимации3DToolStripMenuItem.CheckOnClick = true;
            this.анимации3DToolStripMenuItem.Name = "анимации3DToolStripMenuItem";
            this.анимации3DToolStripMenuItem.Size = new System.Drawing.Size(320, 22);
            this.анимации3DToolStripMenuItem.Text = "Анимации вкл/выкл (N)";
            this.анимации3DToolStripMenuItem.Click += new System.EventHandler(this.анимации3DToolStripMenuItem_Click);
            // 
            // объектыToolStripMenuItem
            // 
            this.объектыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.обМальчикПоворотВлевоToolStripMenuItem,
            this.обМальчикПоворотВправоToolStripMenuItem,
            this.обМальчикМасштабМинусToolStripMenuItem,
            this.обМальчикМасштабПлюсToolStripMenuItem,
            this.обМальчикКомбоToolStripMenuItem,
            this.обРазделитель1ToolStripSeparator,
            this.обВоронаПоворотВлевоToolStripMenuItem,
            this.обВоронаПоворотВправоToolStripMenuItem,
            this.обВоронаМасштабМинусToolStripMenuItem,
            this.обВоронаМасштабПлюсToolStripMenuItem,
            this.обВоронаКомбоToolStripMenuItem,
            this.обРазделитель2ToolStripSeparator,
            this.обСбросТрансформацийToolStripMenuItem});
            this.объектыToolStripMenuItem.Name = "объектыToolStripMenuItem";
            this.объектыToolStripMenuItem.Size = new System.Drawing.Size(67, 20);
            this.объектыToolStripMenuItem.Text = "Объекты";
            // 
            // освещениеToolStripMenuItem
            // 
            this.освещениеToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.обСветЯрчеToolStripMenuItem,
            this.обСветТемнееToolStripMenuItem,
            this.обСбросСветаToolStripMenuItem});
            this.освещениеToolStripMenuItem.Name = "освещениеToolStripMenuItem";
            this.освещениеToolStripMenuItem.Size = new System.Drawing.Size(81, 20);
            this.освещениеToolStripMenuItem.Text = "Освещение";
            // 
            // обМальчикПоворотВлевоToolStripMenuItem
            // 
            this.обМальчикПоворотВлевоToolStripMenuItem.Name = "обМальчикПоворотВлевоToolStripMenuItem";
            this.обМальчикПоворотВлевоToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обМальчикПоворотВлевоToolStripMenuItem.Text = "Мальчик: поворот влево";
            this.обМальчикПоворотВлевоToolStripMenuItem.Click += new System.EventHandler(this.обМальчикПоворотВлевоToolStripMenuItem_Click);
            // 
            // обМальчикПоворотВправоToolStripMenuItem
            // 
            this.обМальчикПоворотВправоToolStripMenuItem.Name = "обМальчикПоворотВправоToolStripMenuItem";
            this.обМальчикПоворотВправоToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обМальчикПоворотВправоToolStripMenuItem.Text = "Мальчик: поворот вправо";
            this.обМальчикПоворотВправоToolStripMenuItem.Click += new System.EventHandler(this.обМальчикПоворотВправоToolStripMenuItem_Click);
            // 
            // обМальчикМасштабМинусToolStripMenuItem
            // 
            this.обМальчикМасштабМинусToolStripMenuItem.Name = "обМальчикМасштабМинусToolStripMenuItem";
            this.обМальчикМасштабМинусToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обМальчикМасштабМинусToolStripMenuItem.Text = "Мальчик: масштаб −";
            this.обМальчикМасштабМинусToolStripMenuItem.Click += new System.EventHandler(this.обМальчикМасштабМинусToolStripMenuItem_Click);
            // 
            // обМальчикМасштабПлюсToolStripMenuItem
            // 
            this.обМальчикМасштабПлюсToolStripMenuItem.Name = "обМальчикМасштабПлюсToolStripMenuItem";
            this.обМальчикМасштабПлюсToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обМальчикМасштабПлюсToolStripMenuItem.Text = "Мальчик: масштаб +";
            this.обМальчикМасштабПлюсToolStripMenuItem.Click += new System.EventHandler(this.обМальчикМасштабПлюсToolStripMenuItem_Click);
            // 
            // обМальчикКомбоToolStripMenuItem
            // 
            this.обМальчикКомбоToolStripMenuItem.Name = "обМальчикКомбоToolStripMenuItem";
            this.обМальчикКомбоToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обМальчикКомбоToolStripMenuItem.Text = "Мальчик: комбинированное";
            this.обМальчикКомбоToolStripMenuItem.Click += new System.EventHandler(this.обМальчикКомбоToolStripMenuItem_Click);
            // 
            // обРазделитель1ToolStripSeparator
            // 
            this.обРазделитель1ToolStripSeparator.Name = "обРазделитель1ToolStripSeparator";
            this.обРазделитель1ToolStripSeparator.Size = new System.Drawing.Size(377, 6);
            // 
            // обВоронаПоворотВлевоToolStripMenuItem
            // 
            this.обВоронаПоворотВлевоToolStripMenuItem.Name = "обВоронаПоворотВлевоToolStripMenuItem";
            this.обВоронаПоворотВлевоToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обВоронаПоворотВлевоToolStripMenuItem.Text = "Ворона: поворот влево";
            this.обВоронаПоворотВлевоToolStripMenuItem.Click += new System.EventHandler(this.обВоронаПоворотВлевоToolStripMenuItem_Click);
            // 
            // обВоронаПоворотВправоToolStripMenuItem
            // 
            this.обВоронаПоворотВправоToolStripMenuItem.Name = "обВоронаПоворотВправоToolStripMenuItem";
            this.обВоронаПоворотВправоToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обВоронаПоворотВправоToolStripMenuItem.Text = "Ворона: поворот вправо";
            this.обВоронаПоворотВправоToolStripMenuItem.Click += new System.EventHandler(this.обВоронаПоворотВправоToolStripMenuItem_Click);
            // 
            // обВоронаМасштабМинусToolStripMenuItem
            // 
            this.обВоронаМасштабМинусToolStripMenuItem.Name = "обВоронаМасштабМинусToolStripMenuItem";
            this.обВоронаМасштабМинусToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обВоронаМасштабМинусToolStripMenuItem.Text = "Ворона: масштаб −";
            this.обВоронаМасштабМинусToolStripMenuItem.Click += new System.EventHandler(this.обВоронаМасштабМинусToolStripMenuItem_Click);
            // 
            // обВоронаМасштабПлюсToolStripMenuItem
            // 
            this.обВоронаМасштабПлюсToolStripMenuItem.Name = "обВоронаМасштабПлюсToolStripMenuItem";
            this.обВоронаМасштабПлюсToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обВоронаМасштабПлюсToolStripMenuItem.Text = "Ворона: масштаб +";
            this.обВоронаМасштабПлюсToolStripMenuItem.Click += new System.EventHandler(this.обВоронаМасштабПлюсToolStripMenuItem_Click);
            // 
            // обВоронаКомбоToolStripMenuItem
            // 
            this.обВоронаКомбоToolStripMenuItem.Name = "обВоронаКомбоToolStripMenuItem";
            this.обВоронаКомбоToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обВоронаКомбоToolStripMenuItem.Text = "Ворона: комбинированное";
            this.обВоронаКомбоToolStripMenuItem.Click += new System.EventHandler(this.обВоронаКомбоToolStripMenuItem_Click);
            // 
            // обРазделитель2ToolStripSeparator
            // 
            this.обРазделитель2ToolStripSeparator.Name = "обРазделитель2ToolStripSeparator";
            this.обРазделитель2ToolStripSeparator.Size = new System.Drawing.Size(377, 6);
            // 
            // обСбросТрансформацийToolStripMenuItem
            // 
            this.обСбросТрансформацийToolStripMenuItem.Name = "обСбросТрансформацийToolStripMenuItem";
            this.обСбросТрансформацийToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обСбросТрансформацийToolStripMenuItem.Text = "Сброс трансформаций объектов";
            this.обСбросТрансформацийToolStripMenuItem.Click += new System.EventHandler(this.обСбросТрансформацийToolStripMenuItem_Click);
            // 
            // обСветЯрчеToolStripMenuItem
            // 
            this.обСветЯрчеToolStripMenuItem.Name = "обСветЯрчеToolStripMenuItem";
            this.обСветЯрчеToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обСветЯрчеToolStripMenuItem.Text = "Ярче";
            this.обСветЯрчеToolStripMenuItem.Click += new System.EventHandler(this.обСветЯрчеToolStripMenuItem_Click);
            // 
            // обСветТемнееToolStripMenuItem
            // 
            this.обСветТемнееToolStripMenuItem.Name = "обСветТемнееToolStripMenuItem";
            this.обСветТемнееToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обСветТемнееToolStripMenuItem.Text = "Темнее";
            this.обСветТемнееToolStripMenuItem.Click += new System.EventHandler(this.обСветТемнееToolStripMenuItem_Click);
            // 
            // обСбросСветаToolStripMenuItem
            // 
            this.обСбросСветаToolStripMenuItem.Name = "обСбросСветаToolStripMenuItem";
            this.обСбросСветаToolStripMenuItem.Size = new System.Drawing.Size(380, 22);
            this.обСбросСветаToolStripMenuItem.Text = "Сброс яркости освещения";
            this.обСбросСветаToolStripMenuItem.Click += new System.EventHandler(this.обСбросСветаToolStripMenuItem_Click);
            // 
            // эффектыРазмытие3DТекстурSeparatorToolStripSeparator
            // 
            this.эффектыРазмытие3DТекстурSeparatorToolStripSeparator.Name = "эффектыРазмытие3DТекстурSeparatorToolStripSeparator";
            this.эффектыРазмытие3DТекстурSeparatorToolStripSeparator.Size = new System.Drawing.Size(317, 6);
            // 
            // обРазмытиеТекстур3DToolStripMenuItem
            // 
            this.обРазмытиеТекстур3DToolStripMenuItem.CheckOnClick = true;
            this.обРазмытиеТекстур3DToolStripMenuItem.Name = "обРазмытиеТекстур3DToolStripMenuItem";
            this.обРазмытиеТекстур3DToolStripMenuItem.Size = new System.Drawing.Size(320, 22);
            this.обРазмытиеТекстур3DToolStripMenuItem.Text = "Размытие текстур 3D вкл/выкл";
            this.обРазмытиеТекстур3DToolStripMenuItem.Click += new System.EventHandler(this.обРазмытиеТекстур3DToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 560);
            this.Controls.Add(this.AnT);
            this.Controls.Add(this.statusStripLabel);
            this.Controls.Add(this.главноеМенюMenuStrip);
            this.KeyPreview = true;
            this.MainMenuStrip = this.главноеМенюMenuStrip;
            this.Name = "MainForm";
            this.Text = "Рыжая ворона - Смирнов Г.В., ПРИ-122";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.главноеМенюMenuStrip.ResumeLayout(false);
            this.главноеМенюMenuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Tao.Platform.Windows.SimpleOpenGlControl AnT;
        private System.Windows.Forms.MenuStrip главноеМенюMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem программаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem полноэкранныйРежимToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem проекцияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ортогональнаяПроекцияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem перспективнаяПроекцияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem камераToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem свободныйПолётToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сценаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem _3DПлощадка1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem криваяДракона2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem растрИРазмытие3ToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator разделительСценыToolStripSeparator;
        private System.Windows.Forms.ToolStripMenuItem размытиеРастраToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator размытиеРадиусSeparatorToolStripSeparator;
        private System.Windows.Forms.ToolStripMenuItem размытиеРадиус1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem размытиеРадиус2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem размытиеРадиус4ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem справкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem управлениеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оПрограммеToolStripMenuItem;
        private System.Windows.Forms.Timer renderTimer;
        private System.Windows.Forms.Label statusStripLabel;
        private System.Windows.Forms.ToolStripMenuItem эффектыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem полётВороныToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem тени3DToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem анимации3DToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator эффектыРазмытие3DТекстурSeparatorToolStripSeparator;
        private System.Windows.Forms.ToolStripMenuItem объектыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem освещениеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обМальчикПоворотВлевоToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обМальчикПоворотВправоToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обМальчикМасштабМинусToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обМальчикМасштабПлюсToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обМальчикКомбоToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator обРазделитель1ToolStripSeparator;
        private System.Windows.Forms.ToolStripMenuItem обВоронаПоворотВлевоToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обВоронаПоворотВправоToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обВоронаМасштабМинусToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обВоронаМасштабПлюсToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обВоронаКомбоToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator обРазделитель2ToolStripSeparator;
        private System.Windows.Forms.ToolStripMenuItem обСбросТрансформацийToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обСветЯрчеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обСветТемнееToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обСбросСветаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem обРазмытиеТекстур3DToolStripMenuItem;
    }
}
