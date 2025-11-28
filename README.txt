Playlist YouTube Extractor (Windows)

Descrição
- Aplicativo Windows Forms que extrai todas as URLs de vídeos de uma playlist do YouTube e exporta para um arquivo CSV.

Como usar
1. Abra o executável.
2. Informe o ID da playlist do YouTube (ex.: PLklYhYZsIZLiFcQYdFSi1ClL1li-qeoCH).
3. Opcional: clique em "Selecionar local" para escolher onde salvar o CSV.
4. Clique em "Extrair URLs".
5. O aplicativo acessa a página pública da playlist no YouTube, extrai os IDs e gera o CSV com cabeçalho "URLs" e uma URL por linha.

Formato do arquivo
- Nome padrão: playlist_[ID]_[data].csv
- Padrão de data: yyyyMMdd (ex.: 20251128)
- Colunas: única coluna chamada "URLs".

Uso sem API
- O aplicativo não utiliza a YouTube Data API.
- Ele faz parsing do conteúdo público da playlist e pagina usando o mecanismo interno (Innertube) quando necessário.

Requisitos do sistema
- Windows 10 ou superior (x64).
- .NET Desktop Runtime 8.0 (se o executável não for auto-contido).
- Conexão com a internet.

Tratamento de erros
- ID de playlist inválido ou não encontrada: mensagem informativa ao usuário.
- Playlist privada/não disponível: mensagem informativa ao usuário.
- Problemas de conexão com o YouTube: mensagem informativa ao usuário.
- Erros inesperados: mensagem com descrição básica.

Observações
- A ordem das URLs segue a ordem da playlist.
- O aplicativo valida o formato das URLs antes de exportar.
