using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using WMPLib;

namespace _9장장
{
    public partial class StarCraftForm : Form
    {
        // === 1. 변수 및 객체 선언 ===
        WindowsMediaPlayer bgmPlayer = new WindowsMediaPlayer();
        System.Media.SoundPlayer sfxPlayer = new System.Media.SoundPlayer();
        Dictionary<string, string> buildOrders = new Dictionary<string, string>();
        System.Windows.Forms.Timer buildTimer;

        // UI 컨트롤
        TextBox txtBuildView;
        TextBox txtMyNote;
        Label lblStatus;
        ProgressBar progBar;
        Button btnBgmToggle;

        // [수정] 화면 전환용 패널 & 픽쳐박스 (이미지 뷰어)
        Panel pnlCenter;
        PictureBox pbTechTree; // 트리뷰 대신 사진을 보여줄 픽쳐박스
        Button btnViewToggle;

        // 대화상자
        FontDialog fontDlg = new FontDialog();
        ColorDialog colorDlg = new ColorDialog();
        SaveFileDialog saveDlg = new SaveFileDialog();
        OpenFileDialog openDlg = new OpenFileDialog();

        // 링크레이블
        LinkLabel lnkCommunity;

        // 버튼 객체 참조
        Button btnZvT, btnZvP, btnZvZ;

        // 마우스 좌표
        Point mousePos = new Point(-100, -100);
        string targetBuild = "";

        public StarCraftForm()
        {
            InitializeComponent();

            // 키보드 이벤트 설정
            this.KeyPreview = true;

            InitializeStarCraftUI();
            InitializeNotepadFeatures();
            LoadBuildData();
            // LoadZergTechTree(); // 이미지를 쓰므로 코드로 로드하는 함수는 제거

            // 이벤트 연결
            this.FormClosing += (s, e) => { if (bgmPlayer != null) bgmPlayer.controls.stop(); };
            this.MouseMove += (s, e) => { mousePos = e.Location; this.Invalidate(); };
            this.KeyDown += StarCraftForm_KeyDown;

            this.DoubleBuffered = true;
            PlayBGM();
        }

        // === 2. UI 구성 ===
        private void InitializeStarCraftUI()
        {
            this.Text = "Zerg Strategy & Note";
            this.Size = new Size(1150, 700); // 화면을 조금 더 넓힘
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // [수정] 배경 이미지 설정 (png로 변경)
            string bgPath = Path.Combine(Application.StartupPath, "images", "sc_bg.png");
            if (File.Exists(bgPath)) { this.BackgroundImage = Image.FromFile(bgPath); this.BackgroundImageLayout = ImageLayout.Stretch; }
            else this.BackColor = Color.Black;

            // 제목
            this.Controls.Add(CreateSCLabel("Zerg Swarm Database & Tactical Note", 320, 20, 24));

            // 왼쪽: 빌드오더 선택 버튼
            this.Controls.Add(CreateSCLabel("[ Official Build Orders ]", 50, 80, 14));

            btnZvT = CreateSCButton("Vs Terran (T)", 50, 120, BtnRace_Click);
            btnZvP = CreateSCButton("Vs Protoss (P)", 50, 180, BtnRace_Click);
            btnZvZ = CreateSCButton("Vs Zerg (Z)", 50, 240, BtnRace_Click);

            // [수정] 중앙 패널 (위치 조정)
            pnlCenter = new Panel();
            pnlCenter.Location = new Point(280, 120); // x좌표를 250 -> 280으로 이동 (버튼과 간격 확보)
            pnlCenter.Size = new Size(450, 350);       // 너비 확장
            pnlCenter.BackColor = Color.Transparent;
            this.Controls.Add(pnlCenter);

            // 빌드오더 텍스트박스
            txtBuildView = new TextBox();
            txtBuildView.Multiline = true;
            txtBuildView.ReadOnly = true;
            txtBuildView.ScrollBars = ScrollBars.Vertical;
            txtBuildView.Dock = DockStyle.Fill;
            txtBuildView.BackColor = Color.FromArgb(20, 20, 20);
            txtBuildView.ForeColor = Color.Lime;
            txtBuildView.Font = new Font("Consolas", 11);
            txtBuildView.Text = ">> SELECT ENEMY RACE (Click or Press Key T/P/Z)...";
            pnlCenter.Controls.Add(txtBuildView);

            // [수정] 테크트리 이미지 뷰어 (PictureBox) 추가
            pbTechTree = new PictureBox();
            pbTechTree.Dock = DockStyle.Fill;
            pbTechTree.SizeMode = PictureBoxSizeMode.Zoom; // 이미지가 박스 안에 꽉 차게 조절
            pbTechTree.Visible = false; // 기본 숨김

            // 이미지 로드 (파일이 있어야 함)
            string techPath = Path.Combine(Application.StartupPath, "images", "zerg_techtree.png");
            if (File.Exists(techPath)) pbTechTree.Image = Image.FromFile(techPath);
            else pbTechTree.BackColor = Color.DarkGray; // 이미지 없으면 회색

            pnlCenter.Controls.Add(pbTechTree);

            // [수정] 뷰 전환 버튼 (배치 수정 및 이름 변경)
            // 텍스트박스 바로 위쪽, 오른쪽 정렬로 배치하여 겹침 방지
            btnViewToggle = CreateSCButton("Tech Tree", 580, 80, BtnToggleView_Click);
            btnViewToggle.Size = new Size(150, 30); // 크기 조절

            // 오른쪽: 나만의 전략 노트
            this.Controls.Add(CreateSCLabel("[ My Secret Strategy ]", 750, 80, 14)); // 위치 조정
            txtMyNote = new TextBox();
            txtMyNote.Multiline = true;
            txtMyNote.ScrollBars = ScrollBars.Vertical;
            txtMyNote.Location = new Point(750, 120);
            txtMyNote.Size = new Size(350, 350);
            txtMyNote.BackColor = Color.FromArgb(30, 30, 30);
            txtMyNote.ForeColor = Color.Yellow;
            txtMyNote.Font = new Font("맑은 고딕", 10);
            txtMyNote.Text = "여기에 나만의 전략을 기록하세요.\r\n(우클릭으로 꾸미기/편집 가능)";
            this.Controls.Add(txtMyNote);

            // 노트 저장/불러오기 버튼
            CreateSCButton("Save Note", 750, 480, BtnSave_Click).Size = new Size(170, 40);
            CreateSCButton("Load Note", 930, 480, BtnLoad_Click).Size = new Size(170, 40);

            // 하단 상태바
            lblStatus = CreateSCLabel("Status: Ready.", 280, 480, 10);
            lblStatus.ForeColor = Color.Yellow;
            this.Controls.Add(lblStatus);

            progBar = new ProgressBar();
            progBar.Location = new Point(280, 500);
            progBar.Size = new Size(450, 15);
            this.Controls.Add(progBar);

            buildTimer = new System.Windows.Forms.Timer();
            buildTimer.Interval = 30;
            buildTimer.Tick += BuildTimer_Tick;

            // 링크 레이블
            lnkCommunity = new LinkLabel();
            lnkCommunity.Text = "StarCraft Strategy Wiki";
            lnkCommunity.LinkColor = Color.LightBlue;
            lnkCommunity.AutoSize = true;
            lnkCommunity.Location = new Point(950, 600);
            lnkCommunity.LinkClicked += (s, e) => {
                try { System.Diagnostics.Process.Start("explorer.exe", "https://liquipedia.net/starcraft/"); } catch { }
            };
            this.Controls.Add(lnkCommunity);

            // BGM 토글 & 닫기 버튼
            btnBgmToggle = CreateSCButton("BGM: ON", 50, 550, BtnBgmToggle_Click);
            btnBgmToggle.Size = new Size(120, 40);
            btnBgmToggle.BackColor = Color.DarkRed;
            btnBgmToggle.ForeColor = Color.White;

            Button btnClose = CreateSCButton("Exit (ESC)", 980, 550, (s, e) => this.Close());
            btnClose.Size = new Size(100, 40);
            btnClose.BackColor = Color.Gray;
            btnClose.ForeColor = Color.White;
        }

        // === 3. 기능 초기화 ===
        private void InitializeNotepadFeatures()
        {
            ContextMenuStrip contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("복사 (Copy)", null, (s, e) => txtMyNote.Copy());
            contextMenu.Items.Add("붙여넣기 (Paste)", null, (s, e) => txtMyNote.Paste());
            contextMenu.Items.Add(new ToolStripSeparator());

            contextMenu.Items.Add("글꼴 변경 (Font)", null, (s, e) => {
                if (fontDlg.ShowDialog() == DialogResult.OK) txtMyNote.Font = fontDlg.Font;
            });
            contextMenu.Items.Add("글자색 변경 (Color)", null, (s, e) => {
                if (colorDlg.ShowDialog() == DialogResult.OK) txtMyNote.ForeColor = colorDlg.Color;
            });

            txtMyNote.ContextMenuStrip = contextMenu;

            saveDlg.Filter = "텍스트 파일 (*.txt)|*.txt";
            openDlg.Filter = "텍스트 파일 (*.txt)|*.txt";
        }

        private void LoadBuildData()
        {
            buildOrders.Add("Vs Terran (T)", "[ 뮤탈리스크 짤짤이 ]\r\n\r\n1. 9 오버로드\r\n2. 12 앞마당 해처리\r\n3. 11 스포닝 풀\r\n4. 13 해처리 (본진)\r\n5. 15 레어 (가스 100)\r\n6. 스파이어 건설 후 뮤탈 생산");
            buildOrders.Add("Vs Protoss (P)", "[ 5해처리 히드라 ]\r\n\r\n1. 9 오버로드\r\n2. 12 앞마당\r\n3. 11 풀\r\n4. 앞마당 가스 후 히드라덴\r\n5. 드론 펌핑하며 해처리 늘리기\r\n6. 발업/사업 후 러시");
            buildOrders.Add("Vs Zerg (Z)", "[ 9발업 저글링 ]\r\n\r\n1. 9 스포닝 풀\r\n2. 8 가스\r\n3. 8 오버로드\r\n4. 가스 100 되면 발업\r\n5. 저글링만 계속 생산하여 압박");
        }

        // === 4. 이벤트 핸들러 ===
        private void StarCraftForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.T) btnZvT.PerformClick();
            else if (e.KeyCode == Keys.P) btnZvP.PerformClick();
            else if (e.KeyCode == Keys.Z) btnZvZ.PerformClick();
            else if (e.KeyCode == Keys.Escape) this.Close();
        }

        // [수정] 뷰 전환 (텍스트박스 <-> 픽쳐박스)
        private void BtnToggleView_Click(object sender, EventArgs e)
        {
            PlayClickSound();
            if (txtBuildView.Visible)
            {
                // 이미지 보여주기
                txtBuildView.Visible = false;
                pbTechTree.Visible = true;
                btnViewToggle.Text = "Build Order"; // 버튼 이름 변경
            }
            else
            {
                // 글자 보여주기
                txtBuildView.Visible = true;
                pbTechTree.Visible = false;
                btnViewToggle.Text = "Tech Tree"; // 버튼 이름 변경
            }
        }

        private void BtnRace_Click(object sender, EventArgs e)
        {
            PlayClickSound();
            Button btn = sender as Button;
            targetBuild = btn.Text;

            // 만약 테크트리 보고있었다면 다시 텍스트뷰로 복귀
            if (pbTechTree.Visible) BtnToggleView_Click(null, null);

            txtBuildView.Text = ">> Decoding Data...";
            progBar.Value = 0;
            lblStatus.Text = "Status: Analyzing...";
            buildTimer.Start();
        }

        private void BuildTimer_Tick(object sender, EventArgs e)
        {
            if (progBar.Value < 100) progBar.Value += 10;
            else
            {
                buildTimer.Stop();
                lblStatus.Text = "Status: Complete.";
                if (buildOrders.ContainsKey(targetBuild)) txtBuildView.Text = buildOrders[targetBuild];
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (saveDlg.ShowDialog() == DialogResult.OK)
                File.WriteAllText(saveDlg.FileName, txtMyNote.Text);
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            if (openDlg.ShowDialog() == DialogResult.OK)
                txtMyNote.Text = File.ReadAllText(openDlg.FileName);
        }

        private void BtnBgmToggle_Click(object sender, EventArgs e)
        {
            if (btnBgmToggle.Text.Contains("ON")) { bgmPlayer.controls.pause(); btnBgmToggle.Text = "BGM: OFF"; btnBgmToggle.BackColor = Color.Gray; }
            else { bgmPlayer.controls.play(); btnBgmToggle.Text = "BGM: ON"; btnBgmToggle.BackColor = Color.DarkRed; }
        }

        // --- 헬퍼 함수들 ---
        private void PlayBGM()
        {
            try
            {
                // [수정] mp3 파일 재생
                string path = Path.Combine(Application.StartupPath, "sounds", "zerg_theme.mp3");
                if (File.Exists(path)) { bgmPlayer.URL = path; bgmPlayer.settings.setMode("loop", true); bgmPlayer.controls.play(); }
            }
            catch { }
        }
        private void PlayClickSound()
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, "sounds", "click.wav");
                if (File.Exists(path)) { sfxPlayer.SoundLocation = path; sfxPlayer.Play(); }
            }
            catch { }
        }
        private Label CreateSCLabel(string text, int x, int y, int size)
        {
            Label lbl = new Label();
            lbl.Text = text; lbl.Font = new Font("Arial", size, FontStyle.Bold);
            lbl.ForeColor = Color.LimeGreen; lbl.BackColor = Color.Transparent;
            lbl.AutoSize = true; lbl.Location = new Point(x, y);
            return lbl;
        }
        private Button CreateSCButton(string text, int x, int y, EventHandler onClick)
        {
            Button btn = new Button();
            btn.Text = text; btn.Location = new Point(x, y); btn.Size = new Size(180, 45);
            btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderColor = Color.LimeGreen; btn.FlatAppearance.BorderSize = 1;
            btn.BackColor = Color.FromArgb(100, 0, 0, 0); btn.ForeColor = Color.LimeGreen;
            btn.Font = new Font("Arial", 11, FontStyle.Bold); btn.Cursor = Cursors.Hand;
            btn.Click += onClick; this.Controls.Add(btn);
            return btn;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            using (Pen borderPen = new Pen(Color.LimeGreen, 3))
            {
                g.DrawRectangle(borderPen, 5, 5, this.Width - 25, this.Height - 45);
            }
            if (mousePos.X > 0 && mousePos.Y > 0)
            {
                using (Pen scopePen = new Pen(Color.FromArgb(180, Color.Red), 1))
                {
                    g.DrawLine(scopePen, mousePos.X - 15, mousePos.Y, mousePos.X + 15, mousePos.Y);
                    g.DrawLine(scopePen, mousePos.X, mousePos.Y - 15, mousePos.X, mousePos.Y + 15);
                    g.DrawEllipse(scopePen, mousePos.X - 10, mousePos.Y - 10, 20, 20);
                }
            }
        }
    }
}