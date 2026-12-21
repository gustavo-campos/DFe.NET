/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace NF3e.Utils.Validacao
{
    /// <summary>
    /// Valida as mensagens XML da NF3e contra os schemas XSD oficiais.
    /// </summary>
    /// <remarks>
    /// <para>Os schemas do pacote <c>PL_NF3E_1.00a_NT2026.004 RTC_1.02</c> (Portal da NF3e, publicado em 02/12/2026)
    /// estão embutidos nesta biblioteca. Para usar outro pacote (ex.: uma NT nova), informe
    /// <see cref="DiretorioSchemas"/> com a pasta que contém os arquivos .xsd.</para>
    /// <para>O processamento de DTD e a resolução de entidades externas ficam desligados (proteção contra XXE). Os
    /// <c>include</c>/<c>import</c> dos schemas são resolvidos somente dentro do pacote (recurso embutido ou pasta).</para>
    /// <para>Os grupos <c>xs:any processContents="skip"</c> não são validados pelo schema do envelope; por isso o
    /// <c>detEvento</c> do <c>eventoNF3e</c> é validado à parte contra o schema do evento específico
    /// (MOC Visão Geral §5: o XML do evento é validado pelo schema do tipo de evento).</para>
    /// </remarks>
    public class ValidadorSchemaNF3e
    {
        /// <summary>Namespace XML da NF3e.</summary>
        public const string NamespaceNF3e = "http://www.portalfiscal.inf.br/nf3e";

        /// <summary>Identificação do pacote de schemas embutido.</summary>
        public const string PacoteSchemasEmbutido = "PL_NF3E_1.00a_NT2026.004 RTC_1.02";

        private const string PrefixoRecurso = "NF3e.Utils.Schemas.";

        private static readonly IDictionary<string, string> SchemaPorElementoRaiz = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "NF3e", "nf3e_v1.00.xsd" },
            { "nf3eProc", "procNF3e_v1.00.xsd" },
            { "retNF3e", "retNF3e_v1.00.xsd" },
            { "consSitNF3e", "consSitNF3e_v1.00.xsd" },
            { "retConsSitNF3e", "retConsSitNF3e_v1.00.xsd" },
            { "consStatServNF3e", "consStatServNF3e_v1.00.xsd" },
            { "retConsStatServNF3e", "retConsStatServNF3e_v1.00.xsd" },
            { "eventoNF3e", "eventoNF3e_v1.00.xsd" },
            { "retEventoNF3e", "retEventoNF3e_v1.00.xsd" },
            { "procEventoNF3e", "procEventoNF3e_v1.00.xsd" },
            { "evCancNF3e", "evCancNF3e_v1.00.xsd" },
            { "evVincPgto", "evVincPgto_v1.00.xsd" },
            { "evCancVincPgto", "evCancVincPgto_v1.00.xsd" }
        };

        private static readonly ConcurrentDictionary<string, XmlSchemaSet> Cache = new ConcurrentDictionary<string, XmlSchemaSet>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Cria o validador usando os schemas embutidos.
        /// </summary>
        public ValidadorSchemaNF3e() : this(null)
        {
        }

        /// <summary>
        /// Cria o validador usando os schemas de uma pasta.
        /// </summary>
        /// <param name="diretorioSchemas">Pasta com os .xsd da NF3e; <c>null</c> ou vazio usa os schemas embutidos.</param>
        public ValidadorSchemaNF3e(string diretorioSchemas)
        {
            DiretorioSchemas = string.IsNullOrWhiteSpace(diretorioSchemas) ? null : diretorioSchemas;
        }

        /// <summary>Pasta dos schemas, ou <c>null</c> quando são usados os schemas embutidos.</summary>
        public string DiretorioSchemas { get; private set; }

        /// <summary>
        /// Devolve o arquivo de schema que valida um elemento raiz da NF3e.
        /// </summary>
        /// <param name="elementoRaiz">Nome local do elemento raiz (ex.: <c>NF3e</c>, <c>eventoNF3e</c>, <c>evCancNF3e</c>).</param>
        /// <returns>O nome do arquivo .xsd, ou <c>null</c> quando o elemento não é uma mensagem conhecida.</returns>
        public static string ObterArquivoSchema(string elementoRaiz)
        {
            string arquivo;
            return elementoRaiz != null && SchemaPorElementoRaiz.TryGetValue(elementoRaiz, out arquivo) ? arquivo : null;
        }

        /// <summary>
        /// Valida um XML da NF3e escolhendo o schema pelo elemento raiz. Para <c>eventoNF3e</c> e
        /// <c>procEventoNF3e</c>, valida também o detalhe do evento (<c>detEvento</c>) contra o schema do tipo de evento.
        /// </summary>
        /// <param name="xml">XML a validar.</param>
        /// <returns>Lista de erros; vazia quando o XML é válido.</returns>
        public IList<string> Validar(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml))
                return new List<string> { "O XML da NF3e não foi informado." };

            XDocument documento;
            try
            {
                documento = CarregarSeguro(xml);
            }
            catch (XmlException ex)
            {
                return new List<string> { "XML mal formado: " + ex.Message };
            }

            var raiz = documento.Root;
            if (raiz == null)
                return new List<string> { "O XML da NF3e não tem elemento raiz." };

            if (raiz.Name.NamespaceName != NamespaceNF3e)
                return new List<string> { string.Format("O elemento raiz {0} não está no namespace {1}.", raiz.Name.LocalName, NamespaceNF3e) };

            var arquivo = ObterArquivoSchema(raiz.Name.LocalName);
            if (arquivo == null)
                return new List<string> { string.Format("O elemento raiz {0} não corresponde a uma mensagem da NF3e conhecida.", raiz.Name.LocalName) };

            var erros = Validar(xml, arquivo);

            foreach (var detEvento in documento.Descendants(XName.Get("detEvento", NamespaceNF3e)))
            {
                var detalhe = detEvento.Elements().FirstOrDefault();
                if (detalhe == null)
                {
                    erros.Add("O grupo detEvento não contém o XML do evento.");
                    continue;
                }

                var arquivoEvento = ObterArquivoSchema(detalhe.Name.LocalName);
                if (arquivoEvento == null)
                {
                    erros.Add(string.Format("O detalhe de evento {0} não tem schema conhecido no pacote {1}.", detalhe.Name.LocalName, PacoteSchemasEmbutido));
                    continue;
                }

                foreach (var erro in Validar(detalhe.ToString(SaveOptions.DisableFormatting), arquivoEvento))
                    erros.Add("detEvento/" + detalhe.Name.LocalName + ": " + erro);
            }

            return erros;
        }

        /// <summary>
        /// Valida um XML contra um arquivo de schema específico do pacote.
        /// </summary>
        /// <param name="xml">XML a validar.</param>
        /// <param name="arquivoSchema">Nome do arquivo .xsd (ex.: <c>nf3e_v1.00.xsd</c>).</param>
        /// <returns>Lista de erros; vazia quando o XML é válido.</returns>
        public IList<string> Validar(string xml, string arquivoSchema)
        {
            var erros = new List<string>();
            var schemas = ObterSchemas(arquivoSchema);

            var configuracao = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = schemas,
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            };
            configuracao.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            configuracao.ValidationEventHandler += (sender, args) =>
            {
                var linha = args.Exception != null ? args.Exception.LineNumber : 0;
                var coluna = args.Exception != null ? args.Exception.LinePosition : 0;
                erros.Add(string.Format("{0} (linha {1}, coluna {2})", args.Message, linha, coluna));
            };

            try
            {
                using (var leitor = XmlReader.Create(new StringReader(xml), configuracao))
                {
                    while (leitor.Read())
                    {
                    }
                }
            }
            catch (XmlException ex)
            {
                erros.Add("XML mal formado: " + ex.Message);
            }

            return erros;
        }

        /// <summary>
        /// Valida o XML e lança exceção quando houver erros.
        /// </summary>
        /// <param name="xml">XML a validar.</param>
        /// <exception cref="ValidacaoSchemaNF3eException">Quando o XML não atende ao schema.</exception>
        public void ValidarOuLancar(string xml)
        {
            var erros = Validar(xml);
            if (erros.Count > 0)
                throw new ValidacaoSchemaNF3eException(erros);
        }

        private XmlSchemaSet ObterSchemas(string arquivoSchema)
        {
            var chave = (DiretorioSchemas ?? "<embutido>") + "|" + arquivoSchema;
            return Cache.GetOrAdd(chave, _ =>
            {
                var resolvedor = new ResolvedorSchemasNF3e(DiretorioSchemas);
                var conjunto = new XmlSchemaSet { XmlResolver = resolvedor };
                var configuracao = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = resolvedor };
                var uri = resolvedor.ResolveUri(null, arquivoSchema);
                using (var fluxo = (Stream)resolvedor.GetEntity(uri, null, typeof(Stream)))
                using (var leitor = XmlReader.Create(fluxo, configuracao, uri.AbsoluteUri))
                {
                    conjunto.Add(null, leitor);
                }

                conjunto.Compile();
                return conjunto;
            });
        }

        private static XDocument CarregarSeguro(string xml)
        {
            var configuracao = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            using (var leitor = XmlReader.Create(new StringReader(xml), configuracao))
            {
                return XDocument.Load(leitor);
            }
        }

        /// <summary>
        /// Resolve os <c>include</c>/<c>import</c> dos schemas somente dentro do pacote (recurso embutido ou pasta).
        /// </summary>
        private sealed class ResolvedorSchemasNF3e : XmlResolver
        {
            private const string Esquema = "nf3e-schema";
            private readonly string _diretorio;

            public ResolvedorSchemasNF3e(string diretorio)
            {
                _diretorio = diretorio;
            }

            public override Uri ResolveUri(Uri baseUri, string relativeUri)
            {
                var arquivo = Path.GetFileName(relativeUri ?? string.Empty);
                return new Uri(Esquema + "://pacote/" + arquivo);
            }

            public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
            {
                var arquivo = Path.GetFileName(absoluteUri.AbsolutePath);

                if (_diretorio != null)
                {
                    var caminho = Path.Combine(_diretorio, arquivo);
                    if (!File.Exists(caminho))
                        throw new FileNotFoundException("Schema da NF3e não encontrado na pasta informada.", caminho);
                    return File.OpenRead(caminho);
                }

                var fluxo = typeof(ValidadorSchemaNF3e).GetTypeInfo().Assembly.GetManifestResourceStream(PrefixoRecurso + arquivo);
                if (fluxo == null)
                    throw new FileNotFoundException("Schema da NF3e não encontrado entre os recursos embutidos.", arquivo);
                return fluxo;
            }
        }
    }
}
