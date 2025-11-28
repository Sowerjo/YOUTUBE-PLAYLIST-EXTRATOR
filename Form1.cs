namespace PlaylistYouTubeExtractor;

public partial class Form1 : Form
{
    private string? _selectedCsvPath;

    public Form1()
    {
        InitializeComponent();
    }

    private async void btnExtract_Click(object sender, EventArgs e)
    {
        var playlistId = txtPlaylistId.Text?.Trim();
        if (string.IsNullOrWhiteSpace(playlistId))
        {
            MessageBox.Show("Informe o ID da playlist.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string defaultDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string defaultName = $"playlist_{playlistId}_{DateTime.Now:yyyyMMdd}.csv";
        string defaultPath = Path.Combine(defaultDir, defaultName);
        string outputPath = _selectedCsvPath ?? defaultPath;

        ToggleBusy(true, "Carregando playlist...");
        try
        {
            var extractor = new Services.YouTubePlaylistExtractor();
            var urls = await extractor.GetPlaylistVideoUrlsAsync(playlistId, default);

            lblCount.Text = $"Vídeos encontrados: {urls.Count}";
            toolStripStatusLabel1.Text = "Gerando CSV...";

            Services.CsvExporter.WriteUrls(outputPath, urls);
            toolStripStatusLabel1.Text = $"CSV salvo em: {outputPath}";

            MessageBox.Show($"Exportação concluída. Arquivo salvo em:\n{outputPath}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Services.PlaylistNotFoundException ex)
        {
            MessageBox.Show(ex.Message, "Playlist inválida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            toolStripStatusLabel1.Text = "Playlist inválida ou não disponível.";
        }
        catch (Services.PlaylistPrivateException ex)
        {
            MessageBox.Show(ex.Message, "Playlist privada", MessageBoxButtons.OK, MessageBoxIcon.Error);
            toolStripStatusLabel1.Text = "Playlist privada ou acesso negado.";
        }
        catch (HttpRequestException)
        {
            MessageBox.Show("Problema de conexão com o YouTube.", "Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            toolStripStatusLabel1.Text = "Falha de conexão.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro inesperado: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            toolStripStatusLabel1.Text = "Erro inesperado.";
        }
        finally
        {
            ToggleBusy(false, "Pronto");
        }
    }

    private void btnSelectSave_Click(object sender, EventArgs e)
    {
        var playlistId = txtPlaylistId.Text?.Trim();
        if (string.IsNullOrWhiteSpace(playlistId))
        {
            playlistId = "playlist";
        }
        saveFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        saveFileDialog1.FileName = $"playlist_{playlistId}_{DateTime.Now:yyyyMMdd}.csv";
        if (saveFileDialog1.ShowDialog(this) == DialogResult.OK)
        {
            _selectedCsvPath = saveFileDialog1.FileName;
            toolStripStatusLabel1.Text = $"Local selecionado: {_selectedCsvPath}";
        }
    }

    private void ToggleBusy(bool busy, string status)
    {
        toolStripStatusLabel1.Text = status;
        progressBar1.Visible = busy;
        btnExtract.Enabled = !busy;
        btnSelectSave.Enabled = !busy;
        txtPlaylistId.Enabled = !busy;
    }
}
