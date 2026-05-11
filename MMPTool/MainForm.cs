using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SC2GCTools.Common;

namespace MMPTool;

public class MainForm : Form
{
    private string mmpPath = "";

    private MMP.Header mmpHeader = new MMP.Header();

    private List<MMP.Entry> mmpEntries = new List<MMP.Entry>();

    private List<MMP.PHDpHeader> phdpHeaders = new List<MMP.PHDpHeader>();

    private List<MMP.PHDpEntry> phdpEntries = new List<MMP.PHDpEntry>();

    private IContainer components;

    private ToolStrip toolStrip1;

    private ToolStripDropDownButton toolStripDropDownButton1;

    private ToolStripMenuItem openItem;

    private ToolStripMenuItem exitItem;

    private StatusStrip statusStrip1;

    private ToolStripStatusLabel statusLabel;

    private TreeView phdpTreeView;

    private TextBox sfxIdxBox;

    private TextBox phdpIdxBox;

    private TextBox phdpEntryOffsetBox;

    private TextBox vagSizeBox;

    private TextBox vagOffsetBox;

    private ContextMenuStrip contextMenuStrip1;

    private ToolStripMenuItem extractItem;

    private ToolStripMenuItem injectItem;

    private Label label1;

    private Label label2;

    private Label label3;

    private Label label4;

    private Label label5;

    private OpenFileDialog mmpOpen;

    private Label label6;

    private TextBox rateBox;

    private SaveFileDialog mmpExtract;

    private OpenFileDialog mmpInject;

    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        phdpTreeView.NodeMouseClick += phdpTreeView_NodeMouseClick;
        phdpTreeView.AfterSelect += phdpTreeView_AfterSelect;
        phdpTreeView.NodeMouseDoubleClick += phdpTreeView_NodeMouseDoubleClick;
        contextMenuStrip1.Opening += contextMenuStrip1_Opening;
    }

    private void phdpTreeView_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
    {
        phdpTreeView.SelectedNode = e.Node;
    }

    private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
    {
        if (phdpTreeView.SelectedNode == null || phdpTreeView.SelectedNode.Tag == null)
            e.Cancel = true;
    }

    private void openItem_Click(object sender, EventArgs e)
    {
        if (mmpOpen.ShowDialog() == DialogResult.OK)
        {
            statusLabel.Text = (mmpPath = mmpOpen.FileName);
            mmpLoad(mmpPath, 0);
        }
    }

    private void exitItem_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private void extractItem_Click(object sender, EventArgs e)
    {
        if (phdpTreeView.SelectedNode == null || phdpTreeView.SelectedNode.Tag == null) return;
        int selectedIndex = (int)phdpTreeView.SelectedNode.Tag;
        int mmpIdx = phdpEntries[selectedIndex].mmpIdx;
        int phdpIdx = phdpEntries[selectedIndex].phdpIdx;
        string fileName = phdpTreeView.SelectedNode.Text;
        mmpExtract.FileName = fileName;
        if (mmpExtract.ShowDialog() == DialogResult.OK)
        {
            string outFile = mmpExtract.FileName;
            if (Path.GetExtension(outFile).ToLower() == ".wav")
                ExtractAsWav(mmpPath, outFile, mmpIdx, phdpIdx);
            else
                Extract(mmpPath, outFile, mmpIdx, phdpIdx);
        }
    }

    private void injectItem_Click(object sender, EventArgs e)
    {
        if (phdpTreeView.SelectedNode == null || phdpTreeView.SelectedNode.Tag == null) return;
        int selectedIndex = (int)phdpTreeView.SelectedNode.Tag;
        int mmpIdx = phdpEntries[selectedIndex].mmpIdx;
        int phdpIdx = phdpEntries[selectedIndex].phdpIdx;
        if (mmpInject.ShowDialog() == DialogResult.OK)
        {
            Inject(mmpPath, mmpInject.FileName, mmpIdx, phdpIdx);
            mmpLoad(mmpPath, selectedIndex);
        }
    }

    private void mmpLoad(string Path, int Selected)
    {
        mmpEntries = new List<MMP.Entry>();
        phdpHeaders = new List<MMP.PHDpHeader>();
        phdpEntries = new List<MMP.PHDpEntry>();
        phdpTreeView.Nodes.Clear();
        phdpTreeView.BeginUpdate();
        using (FileStream fileStream = new FileStream(Path, FileMode.Open))
        {
            using BinaryReader br = new BinaryReader(fileStream);
            mmpHeader = new MMP.Header(br);
            for (int i = 0; i < mmpHeader.EntryCount; i++)
            {
                MMP.Entry entry = new MMP.Entry(br);
                mmpEntries.Add(entry);
                long position = fileStream.Position;
                if (entry.HeaderSize != 0)
                {
                    long offset = entry.HeaderOffset;
                    fileStream.Seek(offset, SeekOrigin.Begin);
                    PHDpRead(fileStream, br, entry, i);
                }
                fileStream.Seek(position, SeekOrigin.Begin);
            }
        }
        phdpTreeView.EndUpdate();
        phdpTreeView.ExpandAll();
        foreach (TreeNode parent in phdpTreeView.Nodes)
        {
            foreach (TreeNode child in parent.Nodes)
            {
                if ((int)child.Tag == Selected)
                {
                    phdpTreeView.SelectedNode = child;
                    goto done;
                }
            }
        }
        if (phdpTreeView.Nodes.Count > 0 && phdpTreeView.Nodes[0].Nodes.Count > 0)
            phdpTreeView.SelectedNode = phdpTreeView.Nodes[0].Nodes[0];
        done:;
    }

    private void PHDpRead(FileStream fs, BinaryReader br, MMP.Entry entry, int idx)
    {
        MMP.PHDpHeader pHDpHeader = (entry.phdpHeader = new MMP.PHDpHeader(br));
        phdpHeaders.Add(pHDpHeader);
        TreeNode parentNode = new TreeNode("PHDp-" + (idx + 1));
        for (int i = 0; i < pHDpHeader.EntryCount; i++)
        {
            _ = fs.Position;
            MMP.PHDpEntry pHDpEntry = PHDpReadEntry(fs, br, entry, pHDpHeader, idx, i);
            entry.phdpEntries.Add(pHDpEntry);
            int flatIndex = phdpEntries.Count;
            phdpEntries.Add(pHDpEntry);
            TreeNode childNode = new TreeNode(pHDpEntry.Name);
            childNode.Tag = flatIndex;
            parentNode.Nodes.Add(childNode);
        }
        phdpTreeView.Nodes.Add(parentNode);
    }

    private MMP.PHDpEntry PHDpReadEntry(FileStream fs, BinaryReader br, MMP.Entry mmpEntry, MMP.PHDpHeader phdpHeader, int mmpIDX, int phdpIDX)
    {
        long position = fs.Position;
        MMP.PHDpEntry pHDpEntry = new MMP.PHDpEntry(br);
        long position2 = fs.Position;
        pHDpEntry.eHOffset = (int)position;
        pHDpEntry.dOffset = pHDpEntry.Offset + mmpEntry.DataOffset;
        pHDpEntry.dSize = pHDpEntry.Size;
        string name = "wave-" + (mmpIDX + 1) + "-" + $"{phdpIDX + 1:d2}";
        pHDpEntry.Name = name;
        pHDpEntry.mmpIdx = mmpIDX;
        pHDpEntry.phdpIdx = phdpIDX;
        fs.Seek(position2, SeekOrigin.Begin);
        return pHDpEntry;
    }

    private void phdpTreeView_AfterSelect(object sender, TreeViewEventArgs e)
    {
        if (e.Node == null || e.Node.Tag == null) return;
        int selectedIndex = (int)e.Node.Tag;
        MMP.PHDpEntry pHDpEntry = phdpEntries[selectedIndex];
        phdpEntryOffsetBox.Text = $"{pHDpEntry.eHOffset:X8}";
        vagOffsetBox.Text = $"{pHDpEntry.dOffset:X8}";
        vagSizeBox.Text = $"{pHDpEntry.dSize:X8}";
        phdpIdxBox.Text = $"{pHDpEntry.mmpIdx:X2}";
        sfxIdxBox.Text = $"{pHDpEntry.phdpIdx:X2}";
        rateBox.Text = GetRate(pHDpEntry.Rate);
    }

    private string GetRate(int val)
    {
        string result = "???";
        switch (val)
        {
            case 1881:
                result = "22050";
                break;
            case 1706:
                result = "20000";
                break;
            case 682:
                result = "8000";
                break;
        }
        return result;
    }

    private void phdpTreeView_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
    {
        if (e.Node == null || e.Node.Tag == null) return;
        int selectedIndex = (int)e.Node.Tag;
        int mmpIdx = phdpEntries[selectedIndex].mmpIdx;
        int phdpIdx = phdpEntries[selectedIndex].phdpIdx;
        int dSize = mmpEntries[mmpIdx].phdpEntries[phdpIdx].dSize;
        long offset = mmpEntries[mmpIdx].phdpEntries[phdpIdx].dOffset;
        byte[] buffer = new byte[16];
        using (FileStream fileStream = new FileStream(mmpPath, FileMode.Open))
        {
            using BinaryReader binaryReader = new BinaryReader(fileStream);
            fileStream.Seek(offset, SeekOrigin.Begin);
            buffer = binaryReader.ReadBytes(dSize);
        }
        int rate = 0;
        int.TryParse(rateBox.Text, out rate);
        if (rate == 0) rate = 22050;
        short[] pcm = VagDecode(buffer);
        byte[] wav = MakeWav(pcm, rate);
        MemoryStream ms = new MemoryStream(wav);
        System.Media.SoundPlayer player = new System.Media.SoundPlayer(ms);
        player.Play();
    }

    private short[] VagDecode(byte[] data)
    {
        double[] f1 = { 0, 60, 115, 98, 122 };
        double[] f2 = { 0, 0, -52, -55, -60 };
        int blocks = data.Length / 16;
        short[] samples = new short[blocks * 28];
        double s1 = 0;
        double s2 = 0;
        int outIdx = 0;
        for (int i = 0; i < blocks; i++)
        {
            int base2 = i * 16;
            int shift = data[base2] & 0x0F;
            int filter = (data[base2] >> 4) & 0x0F;
            if (filter > 4) filter = 0;
            double fa = f1[filter];
            double fb = f2[filter];
            for (int j = 0; j < 14; j++)
            {
                byte b = data[base2 + 2 + j];
                int lo = b & 0x0F;
                int hi = (b >> 4) & 0x0F;
                if (lo > 7) lo -= 16;
                if (hi > 7) hi -= 16;
                double d = (lo << 12) >> shift;
                d = d + s1 * fa / 64.0 + s2 * fb / 64.0;
                s2 = s1;
                s1 = d;
                if (d > 32767) d = 32767;
                if (d < -32768) d = -32768;
                samples[outIdx++] = (short)d;
                d = (hi << 12) >> shift;
                d = d + s1 * fa / 64.0 + s2 * fb / 64.0;
                s2 = s1;
                s1 = d;
                if (d > 32767) d = 32767;
                if (d < -32768) d = -32768;
                samples[outIdx++] = (short)d;
            }
        }
        return samples;
    }

    private byte[] MakeWav(short[] pcm, int rate)
    {
        int dataSize = pcm.Length * 2;
        byte[] wav = new byte[44 + dataSize];
        MemoryStream ms = new MemoryStream(wav);
        BinaryWriter bw = new BinaryWriter(ms);
        bw.Write(new char[] { 'R', 'I', 'F', 'F' });
        bw.Write(36 + dataSize);
        bw.Write(new char[] { 'W', 'A', 'V', 'E' });
        bw.Write(new char[] { 'f', 'm', 't', ' ' });
        bw.Write(16);
        bw.Write((short)1);
        bw.Write((short)1);
        bw.Write(rate);
        bw.Write(rate * 2);
        bw.Write((short)2);
        bw.Write((short)16);
        bw.Write(new char[] { 'd', 'a', 't', 'a' });
        bw.Write(dataSize);
        for (int i = 0; i < pcm.Length; i++)
            bw.Write(pcm[i]);
        return wav;
    }

    private void Extract(string mmpFileName, string vagFileName, int mmpIdx, int phdpIdx)
    {
        byte[] buffer = new byte[16];
        int dSize = mmpEntries[mmpIdx].phdpEntries[phdpIdx].dSize;
        _ = mmpEntries[mmpIdx].phdpEntries[phdpIdx].dHOffset;
        long offset = mmpEntries[mmpIdx].phdpEntries[phdpIdx].dOffset;
        using (FileStream fileStream = new FileStream(mmpFileName, FileMode.Open))
        {
            using BinaryReader binaryReader = new BinaryReader(fileStream);
            fileStream.Seek(offset, SeekOrigin.Begin);
            buffer = binaryReader.ReadBytes(dSize);
        }
        using FileStream output = new FileStream(vagFileName, FileMode.Create);
        using BinaryWriter binaryWriter = new BinaryWriter(output);
        binaryWriter.Write(buffer);
    }

    private void ExtractAsWav(string mmpFileName, string wavFileName, int mmpIdx, int phdpIdx)
    {
        byte[] buffer = new byte[16];
        int dSize = mmpEntries[mmpIdx].phdpEntries[phdpIdx].dSize;
        long offset = mmpEntries[mmpIdx].phdpEntries[phdpIdx].dOffset;
        using (FileStream fileStream = new FileStream(mmpFileName, FileMode.Open))
        {
            using BinaryReader binaryReader = new BinaryReader(fileStream);
            fileStream.Seek(offset, SeekOrigin.Begin);
            buffer = binaryReader.ReadBytes(dSize);
        }
        int rate = 0;
        int.TryParse(rateBox.Text, out rate);
        if (rate == 0) rate = 22050;
        short[] pcm = VagDecode(buffer);
        byte[] wav = MakeWav(pcm, rate);
        File.WriteAllBytes(wavFileName, wav);
    }

    private void Inject(string mmpFileName, string vagFileName, int mmpIdx, int phdpIdx)
    {
        byte[] buffer = new byte[16];
        int num = 0;
        using (FileStream fileStream = new FileStream(vagFileName, FileMode.Open))
        {
            using BinaryReader binaryReader = new BinaryReader(fileStream);
            num = (int)fileStream.Length;
            buffer = binaryReader.ReadBytes(num);
        }
        using FileStream fileStream2 = new FileStream(mmpFileName, FileMode.Open);
        using BinaryWriter binaryWriter = new BinaryWriter(fileStream2);
        byte[] array = new byte[16];
        byte[] array2 = new byte[16];
        BinaryReader binaryReader2 = new BinaryReader(fileStream2);
        fileStream2.Seek(0L, SeekOrigin.Begin);
        array = binaryReader2.ReadBytes(mmpEntries[mmpIdx].phdpEntries[phdpIdx].dOffset);
        long num2 = mmpEntries[mmpIdx].phdpEntries[phdpIdx].dOffset + mmpEntries[mmpIdx].phdpEntries[phdpIdx].dSize;
        int count = (int)(fileStream2.Length - num2);
        fileStream2.Seek(num2, SeekOrigin.Begin);
        array2 = binaryReader2.ReadBytes(count);
        fileStream2.Seek(0L, SeekOrigin.Begin);
        binaryWriter.Write(array);
        binaryWriter.Write(buffer);
        binaryWriter.Write(array2);
        int num3 = num - mmpEntries[mmpIdx].phdpEntries[phdpIdx].dSize;
        mmpHeader.Size += num3;
        fileStream2.Seek(4L, SeekOrigin.Begin);
        binaryWriter.Write(mmpHeader.Size);
        for (int i = 0; i < mmpHeader.EntryCount; i++)
        {
            if (i < mmpIdx)
            {
                continue;
            }
            long num4 = 24 + i * 16;
            int headerOffset = mmpEntries[i].HeaderOffset;
            int dataOffset = mmpEntries[i].DataOffset;
            int dataSize = mmpEntries[i].DataSize;
            dataSize += num3;
            if (i == mmpIdx)
            {
                fileStream2.Seek(num4 + 12, SeekOrigin.Begin);
                binaryWriter.Write(dataSize);
                fileStream2.Seek(mmpEntries[i].HeaderOffset + 12, SeekOrigin.Begin);
                binaryWriter.Write(dataSize);
                fileStream2.Seek(mmpEntries[mmpIdx].phdpEntries[phdpIdx].eHOffset + 56, SeekOrigin.Begin);
                binaryWriter.Write(num);
                int offset = mmpEntries[mmpIdx].phdpEntries[phdpIdx].Offset;
                for (int j = 0; j < mmpEntries[i].phdpHeader.EntryCount; j++)
                {
                    if (j > phdpIdx)
                    {
                        int num5 = mmpEntries[i].phdpEntries[j].eHOffset + 60;
                        int offset2 = mmpEntries[i].phdpEntries[j].Offset;
                        if (offset2 > offset)
                        {
                            offset2 += num3;
                            fileStream2.Seek(num5, SeekOrigin.Begin);
                            binaryWriter.Write(offset2);
                        }
                    }
                }
            }
            else
            {
                headerOffset += num3;
                dataOffset += num3;
                fileStream2.Seek(num4, SeekOrigin.Begin);
                binaryWriter.Write(headerOffset);
                fileStream2.Seek(num4 + 8, SeekOrigin.Begin);
                binaryWriter.Write(dataOffset);
            }
        }
        fileStream2.SetLength(mmpHeader.Size);
        int num6 = 32 - mmpHeader.Size % 32;
        if (num6 != 32)
        {
            byte[] buffer2 = new byte[num6];
            fileStream2.Seek(0L, SeekOrigin.End);
            binaryWriter.Write(buffer2);
            mmpHeader.Size += num6;
            fileStream2.Seek(4L, SeekOrigin.Begin);
            binaryWriter.Write(mmpHeader.Size);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MMPTool.MainForm));
        this.toolStrip1 = new System.Windows.Forms.ToolStrip();
        this.toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
        this.openItem = new System.Windows.Forms.ToolStripMenuItem();
        this.exitItem = new System.Windows.Forms.ToolStripMenuItem();
        this.statusStrip1 = new System.Windows.Forms.StatusStrip();
        this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
        this.phdpTreeView = new System.Windows.Forms.TreeView();
        this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.extractItem = new System.Windows.Forms.ToolStripMenuItem();
        this.injectItem = new System.Windows.Forms.ToolStripMenuItem();
        this.sfxIdxBox = new System.Windows.Forms.TextBox();
        this.phdpIdxBox = new System.Windows.Forms.TextBox();
        this.phdpEntryOffsetBox = new System.Windows.Forms.TextBox();
        this.vagSizeBox = new System.Windows.Forms.TextBox();
        this.vagOffsetBox = new System.Windows.Forms.TextBox();
        this.label1 = new System.Windows.Forms.Label();
        this.label2 = new System.Windows.Forms.Label();
        this.label3 = new System.Windows.Forms.Label();
        this.label4 = new System.Windows.Forms.Label();
        this.label5 = new System.Windows.Forms.Label();
        this.mmpOpen = new System.Windows.Forms.OpenFileDialog();
        this.label6 = new System.Windows.Forms.Label();
        this.rateBox = new System.Windows.Forms.TextBox();
        this.mmpExtract = new System.Windows.Forms.SaveFileDialog();
        this.mmpInject = new System.Windows.Forms.OpenFileDialog();
        this.toolStrip1.SuspendLayout();
        this.statusStrip1.SuspendLayout();
        this.contextMenuStrip1.SuspendLayout();
        base.SuspendLayout();
        this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.toolStripDropDownButton1 });
        this.toolStrip1.Location = new System.Drawing.Point(0, 0);
        this.toolStrip1.Name = "toolStrip1";
        this.toolStrip1.Size = new System.Drawing.Size(520, 25);
        this.toolStrip1.TabIndex = 0;
        this.toolStrip1.Text = "toolStrip1";
        this.toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.openItem, this.exitItem });
        this.toolStripDropDownButton1.Image = (System.Drawing.Image)resources.GetObject("toolStripDropDownButton1.Image");
        this.toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
        this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
        this.toolStripDropDownButton1.ShowDropDownArrow = false;
        this.toolStripDropDownButton1.Size = new System.Drawing.Size(29, 22);
        this.toolStripDropDownButton1.Text = "File";
        this.openItem.Name = "openItem";
        this.openItem.Size = new System.Drawing.Size(103, 22);
        this.openItem.Text = "Open";
        this.openItem.Click += new System.EventHandler(openItem_Click);
        this.exitItem.Name = "exitItem";
        this.exitItem.Size = new System.Drawing.Size(103, 22);
        this.exitItem.Text = "Exit";
        this.exitItem.Click += new System.EventHandler(exitItem_Click);
        this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.statusLabel });
        this.statusStrip1.Location = new System.Drawing.Point(0, 428);
        this.statusStrip1.Name = "statusStrip1";
        this.statusStrip1.Size = new System.Drawing.Size(520, 22);
        this.statusStrip1.TabIndex = 1;
        this.statusStrip1.Text = "statusStrip1";
        this.statusLabel.Name = "statusLabel";
        this.statusLabel.Size = new System.Drawing.Size(64, 17);
        this.statusLabel.Text = "Load a file!";
        this.phdpTreeView.ContextMenuStrip = this.contextMenuStrip1;
        this.phdpTreeView.Location = new System.Drawing.Point(12, 28);
        this.phdpTreeView.Name = "phdpTreeView";
        this.phdpTreeView.Size = new System.Drawing.Size(120, 381);
        this.phdpTreeView.TabIndex = 2;
        this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.extractItem, this.injectItem });
        this.contextMenuStrip1.Name = "contextMenuStrip1";
        this.contextMenuStrip1.Size = new System.Drawing.Size(111, 48);
        this.extractItem.Name = "extractItem";
        this.extractItem.Size = new System.Drawing.Size(110, 22);
        this.extractItem.Text = "Extract";
        this.extractItem.Click += new System.EventHandler(extractItem_Click);
        this.injectItem.Name = "injectItem";
        this.injectItem.Size = new System.Drawing.Size(110, 22);
        this.injectItem.Text = "Inject";
        this.injectItem.Click += new System.EventHandler(injectItem_Click);
        this.sfxIdxBox.Location = new System.Drawing.Point(286, 28);
        this.sfxIdxBox.Name = "sfxIdxBox";
        this.sfxIdxBox.ReadOnly = true;
        this.sfxIdxBox.Size = new System.Drawing.Size(32, 20);
        this.sfxIdxBox.TabIndex = 3;
        this.sfxIdxBox.Text = "0000";
        this.phdpIdxBox.Location = new System.Drawing.Point(197, 28);
        this.phdpIdxBox.Name = "phdpIdxBox";
        this.phdpIdxBox.ReadOnly = true;
        this.phdpIdxBox.Size = new System.Drawing.Size(32, 20);
        this.phdpIdxBox.TabIndex = 4;
        this.phdpIdxBox.Text = "0000";
        this.phdpEntryOffsetBox.Location = new System.Drawing.Point(411, 28);
        this.phdpEntryOffsetBox.Name = "phdpEntryOffsetBox";
        this.phdpEntryOffsetBox.ReadOnly = true;
        this.phdpEntryOffsetBox.Size = new System.Drawing.Size(60, 20);
        this.phdpEntryOffsetBox.TabIndex = 6;
        this.phdpEntryOffsetBox.Text = "00000000";
        this.vagSizeBox.Location = new System.Drawing.Point(227, 90);
        this.vagSizeBox.Name = "vagSizeBox";
        this.vagSizeBox.ReadOnly = true;
        this.vagSizeBox.Size = new System.Drawing.Size(60, 20);
        this.vagSizeBox.TabIndex = 5;
        this.vagSizeBox.Text = "00000000";
        this.vagOffsetBox.Location = new System.Drawing.Point(374, 90);
        this.vagOffsetBox.Name = "vagOffsetBox";
        this.vagOffsetBox.ReadOnly = true;
        this.vagOffsetBox.Size = new System.Drawing.Size(60, 20);
        this.vagOffsetBox.TabIndex = 7;
        this.vagOffsetBox.Text = "00000000";
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(194, 93);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(27, 13);
        this.label1.TabIndex = 8;
        this.label1.Text = "Size";
        this.label2.AutoSize = true;
        this.label2.Location = new System.Drawing.Point(333, 93);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(35, 13);
        this.label2.TabIndex = 9;
        this.label2.Text = "Offset";
        this.label3.AutoSize = true;
        this.label3.Location = new System.Drawing.Point(343, 31);
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size(62, 13);
        this.label3.TabIndex = 10;
        this.label3.Text = "Entry Offset";
        this.label4.AutoSize = true;
        this.label4.Location = new System.Drawing.Point(253, 31);
        this.label4.Name = "label4";
        this.label4.Size = new System.Drawing.Size(27, 13);
        this.label4.TabIndex = 11;
        this.label4.Text = "SFX";
        this.label5.AutoSize = true;
        this.label5.Location = new System.Drawing.Point(155, 31);
        this.label5.Name = "label5";
        this.label5.Size = new System.Drawing.Size(36, 13);
        this.label5.TabIndex = 12;
        this.label5.Text = "PHDp";
        this.mmpOpen.Filter = "MMP files|*.mmp|All files|*.*";
        this.label6.AutoSize = true;
        this.label6.Location = new System.Drawing.Point(164, 128);
        this.label6.Name = "label6";
        this.label6.Size = new System.Drawing.Size(57, 13);
        this.label6.TabIndex = 15;
        this.label6.Text = "Frequency";
        this.rateBox.Location = new System.Drawing.Point(227, 125);
        this.rateBox.Name = "rateBox";
        this.rateBox.ReadOnly = true;
        this.rateBox.Size = new System.Drawing.Size(40, 20);
        this.rateBox.TabIndex = 14;
        this.rateBox.Text = "0";
        this.rateBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.mmpExtract.Filter = "VAG files|*.vag|WAV files|*.wav|All files|*.*";
        this.mmpInject.Filter = "VAG files|*.vag|All files|*.*";
        base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        base.ClientSize = new System.Drawing.Size(520, 450);
        base.Controls.Add(this.label6);
        base.Controls.Add(this.rateBox);
        base.Controls.Add(this.label5);
        base.Controls.Add(this.label4);
        base.Controls.Add(this.label3);
        base.Controls.Add(this.label2);
        base.Controls.Add(this.label1);
        base.Controls.Add(this.vagOffsetBox);
        base.Controls.Add(this.phdpEntryOffsetBox);
        base.Controls.Add(this.vagSizeBox);
        base.Controls.Add(this.phdpIdxBox);
        base.Controls.Add(this.sfxIdxBox);
        base.Controls.Add(this.phdpTreeView);
        base.Controls.Add(this.statusStrip1);
        base.Controls.Add(this.toolStrip1);
        base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        base.MaximizeBox = false;
        base.Name = "MainForm";
        base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "MMP Tool 0.2";
        base.Load += new System.EventHandler(MainForm_Load);
        this.toolStrip1.ResumeLayout(false);
        this.toolStrip1.PerformLayout();
        this.statusStrip1.ResumeLayout(false);
        this.statusStrip1.PerformLayout();
        this.contextMenuStrip1.ResumeLayout(false);
        base.ResumeLayout(false);
        base.PerformLayout();
    }
}
