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
using System.Globalization;
using System.Threading.Tasks;
using System.Xml;
using CTe.CTeOSDocumento.Common;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;
using NF3e.Classes.Flags;
using NF3e.Classes.Servicos;
using NF3e.Classes.Servicos.Autorizacao;
using NF3e.Classes.Servicos.Consulta;
using NF3e.Classes.Servicos.Evento;
using NF3e.Classes.Tributacao;
using NF3e.Classes.Servicos.Status;
using NF3e.Servicos.Configuracao;
using NF3e.Servicos.Retornos;
using NF3e.Servicos.Wsdl;
using NF3e.Utils.Enderecos;
using NF3e.Utils.Extensoes;
using NF3e.Utils.Validacao;
using NF3e.Utils.Xml;
using NF3e.Wsdl.Servicos;
using NF3eDocumento = NF3e.Classes.NF3e;

namespace NF3e.Servicos
{
    /// <summary>
    /// Implementação da fachada de serviços da NF3e.
    /// </summary>
    /// <remarks>
    /// <para>Fluxo da autorização (MOC NF3e, Visão Geral §4.3): a NF3e é assinada, validada contra o schema,
    /// compactada (GZip + Base64) e enviada ao NF3eRecepcaoSinc, que responde de forma síncrona com <c>retNF3e</c>.</para>
    /// <para>A biblioteca não altera nem calcula valores: preenche somente o que o MOC atribui ao emissor do XML
    /// (Id/cDV da chave, QR Code e assinatura).</para>
    /// </remarks>
    public sealed class ServicosNF3e : IServicosNF3e
    {
        private readonly ConfiguracaoServicoNF3e _configuracao;
        private readonly INF3eWsdlFactory _wsdlFactory;
        private readonly ValidadorSchemaNF3e _validador;

        /// <summary>
        /// Cria a fachada com a configuração e, opcionalmente, outra fábrica de clientes SOAP.
        /// </summary>
        /// <param name="configuracao">Configuração (UF, ambiente, certificado, timeout).</param>
        /// <param name="wsdlFactory">Fábrica de clientes SOAP; <c>null</c> usa <see cref="NF3eWsdlFactory"/>.</param>
        public ServicosNF3e(ConfiguracaoServicoNF3e configuracao, INF3eWsdlFactory wsdlFactory = null)
        {
            if (configuracao == null) throw new ArgumentNullException(nameof(configuracao));
            _configuracao = configuracao;
            _wsdlFactory = wsdlFactory ?? new NF3eWsdlFactory();
            _validador = new ValidadorSchemaNF3e(configuracao.DiretorioSchemas);
        }

        /// <inheritdoc />
        public string Preparar(NF3eDocumento nf3e)
        {
            if (nf3e == null || nf3e.infNF3e == null || nf3e.infNF3e.ide == null)
                throw new ArgumentException("A NF3e precisa do grupo infNF3e/ide.", nameof(nf3e));
            ExigirCertificado();

            if (string.IsNullOrEmpty(nf3e.infNF3e.versao))
                nf3e.infNF3e.versao = _configuracao.VersaoLeiaute;

            var ide = nf3e.infNF3e.ide;
            nf3e.GerarChave();
            nf3e.AdicionarQrCode(_configuracao.ObterUrls(ide.cUF, ide.tpAmb).QrCode, _configuracao.Certificado);
            nf3e.Assinar(_configuracao.Certificado);

            var xml = nf3e.ObterXmlString();
            Validar(xml);
            return xml;
        }

        /// <inheritdoc />
        public RetornoAutorizacaoNF3e Autorizar(NF3eDocumento nf3e)
        {
            var xml = Preparar(nf3e);
            var ide = nf3e.infNF3e.ide;
            var cliente = CriarCliente(ServicoNF3e.Recepcao, _configuracao.ObterUrls(ide.cUF, ide.tpAmb));
            var retorno = cliente.Executar(CarregarXml(xml));
            return MontarRetornoAutorizacao(xml, retorno.OuterXml);
        }

        /// <inheritdoc />
        public async Task<RetornoAutorizacaoNF3e> AutorizarAsync(NF3eDocumento nf3e)
        {
            var xml = Preparar(nf3e);
            var ide = nf3e.infNF3e.ide;
            return await EnviarAsync(xml, ide.cUF, ide.tpAmb).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<RetornoAutorizacaoNF3e> EnviarXmlAssinadoAsync(string xmlNF3eAssinada)
        {
            Validar(xmlNF3eAssinada);
            var nf3e = ExtNF3e.CarregarDeXmlString(xmlNF3eAssinada);
            var ide = nf3e.infNF3e.ide;
            return await EnviarAsync(xmlNF3eAssinada, ide.cUF, ide.tpAmb).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<RetornoServicoNF3e<RetConsSitNF3e>> ConsultarSituacaoAsync(string chave)
        {
            if (chave == null || chave.Length != 44) throw new ArgumentException("A chave de acesso da NF3e deve ter 44 caracteres.", nameof(chave));

            var uf = ObterUfDaChave(chave);
            var consulta = new ConsSitNF3e { versao = _configuracao.VersaoLeiaute, tpAmb = _configuracao.tpAmb, chNF3e = chave };
            var xml = FuncoesXml.ClasseParaXmlString(consulta);
            Validar(xml);

            var cliente = CriarCliente(ServicoNF3e.Consulta, _configuracao.ObterUrls(uf, _configuracao.tpAmb));
            var retorno = await cliente.ExecutarAsync(CarregarXml(xml)).ConfigureAwait(false);
            return new RetornoServicoNF3e<RetConsSitNF3e>(xml, retorno.OuterXml, FuncoesXml.XmlStringParaClasse<RetConsSitNF3e>(retorno.OuterXml));
        }

        /// <inheritdoc />
        public async Task<RetornoServicoNF3e<RetConsStatServNF3e>> ConsultarStatusServicoAsync()
        {
            var consulta = new ConsStatServNF3e { versao = _configuracao.VersaoLeiaute, tpAmb = _configuracao.tpAmb };
            var xml = FuncoesXml.ClasseParaXmlString(consulta);
            Validar(xml);

            var cliente = CriarCliente(ServicoNF3e.StatusServico, _configuracao.ObterUrls(_configuracao.cUF, _configuracao.tpAmb));
            var retorno = await cliente.ExecutarAsync(CarregarXml(xml)).ConfigureAwait(false);
            return new RetornoServicoNF3e<RetConsStatServNF3e>(xml, retorno.OuterXml, FuncoesXml.XmlStringParaClasse<RetConsStatServNF3e>(retorno.OuterXml));
        }

        /// <inheritdoc />
        public async Task<RetornoEventoNF3e> EnviarEventoAsync(EventoNF3e evento)
        {
            if (evento == null || evento.infEvento == null) throw new ArgumentNullException(nameof(evento));
            ExigirCertificado();

            if (string.IsNullOrEmpty(evento.versao)) evento.versao = _configuracao.VersaoLeiaute;
            evento.GerarId();
            evento.Assinar(_configuracao.Certificado);

            var xml = evento.ObterXmlString();
            Validar(xml);

            var uf = ObterUfDaChave(evento.infEvento.chNF3e);
            var cliente = CriarCliente(ServicoNF3e.RecepcaoEvento, _configuracao.ObterUrls(uf, evento.infEvento.tpAmb));
            var retorno = await cliente.ExecutarAsync(CarregarXml(xml)).ConfigureAwait(false);

            return ProcessarRetorno(xml, retorno.OuterXml, retornoXml =>
            {
                var ret = FuncoesXml.XmlStringParaClasse<RetEventoNF3e>(retornoXml);
                var resultado = new RetornoEventoNF3e(xml, retornoXml, ret, null);
                return resultado.Registrado
                    ? new RetornoEventoNF3e(xml, retornoXml, ret, ComposicaoXmlNF3e.MontarProcEvento(xml, retornoXml, evento.versao))
                    : resultado;
            });
        }

        /// <inheritdoc />
        public Task<RetornoEventoNF3e> CancelarAsync(string chave, string cnpjAutor, string nProt, string xJust, DateTimeOffset? dhEvento = null, int nSeqEvento = 1)
        {
            return EnviarEventoAsync(MontarEvento(chave, cnpjAutor, TipoEventoNF3e.Cancelamento, nSeqEvento, dhEvento,
                new EvCancNF3e { nProt = nProt, xJust = xJust }));
        }

        /// <inheritdoc />
        public Task<RetornoEventoNF3e> VincularPagamentoAsync(string chave, string cnpjAutor, string nProt, PagamentoRTC pagamento, int nSeqEvento = 1, DateTimeOffset? dhEvento = null)
        {
            if (pagamento == null) throw new ArgumentNullException(nameof(pagamento));

            return EnviarEventoAsync(MontarEvento(chave, cnpjAutor, TipoEventoNF3e.VinculacaoPagamento, nSeqEvento, dhEvento,
                new EvVincPgto { nProt = nProt, pgto = pagamento }));
        }

        /// <inheritdoc />
        public Task<RetornoEventoNF3e> CancelarVinculacaoPagamentoAsync(string chave, string cnpjAutor, string nProt, string nProtVincPgto, int nSeqEvento = 1, DateTimeOffset? dhEvento = null)
        {
            return EnviarEventoAsync(MontarEvento(chave, cnpjAutor, TipoEventoNF3e.CancelamentoVinculacaoPagamento, nSeqEvento, dhEvento,
                new EvCancVincPgto { nProt = nProt, nProtVincPgto = nProtVincPgto }));
        }

        private EventoNF3e MontarEvento(string chave, string cnpjAutor, TipoEventoNF3e tipo, int nSeqEvento, DateTimeOffset? dhEvento, DetalheEventoNF3e detalhe)
        {
            if (chave == null || chave.Length != 44) throw new ArgumentException("A chave de acesso da NF3e deve ter 44 caracteres.", nameof(chave));

            return new EventoNF3e
            {
                versao = _configuracao.VersaoLeiaute,
                infEvento = new InfEventoNF3e
                {
                    // Regra K02 (MOC VG §5): o órgão de recepção é a UF autorizadora, isto é, a UF do emitente (cUF da chave).
                    cOrgao = chave.Substring(0, 2),
                    tpAmb = _configuracao.tpAmb,
                    CNPJ = cnpjAutor,
                    chNF3e = chave,
                    dhEvento = dhEvento ?? DateTimeOffset.Now,
                    TipoEvento = tipo,
                    nSeqEvento = nSeqEvento,
                    detEvento = new DetEventoNF3e
                    {
                        versaoEvento = _configuracao.VersaoLeiaute,
                        Evento = detalhe
                    }
                }
            };
        }

        /// <summary>
        /// Não há recursos não gerenciados próprios; o certificado pertence a quem criou a configuração.
        /// </summary>
        public void Dispose()
        {
        }

        private async Task<RetornoAutorizacaoNF3e> EnviarAsync(string xml, Estado uf, TipoAmbiente ambiente)
        {
            var cliente = CriarCliente(ServicoNF3e.Recepcao, _configuracao.ObterUrls(uf, ambiente));
            var retorno = await cliente.ExecutarAsync(CarregarXml(xml)).ConfigureAwait(false);
            return MontarRetornoAutorizacao(xml, retorno.OuterXml);
        }

        private RetornoAutorizacaoNF3e MontarRetornoAutorizacao(string xmlEnvio, string retornoXml)
        {
            return ProcessarRetorno(xmlEnvio, retornoXml, xml =>
            {
                var ret = FuncoesXml.XmlStringParaClasse<RetNF3e>(xml);
                var parcial = new RetornoAutorizacaoNF3e(xmlEnvio, xml, ret, null);
                if (!parcial.Autorizada)
                    return parcial;

                var protXml = ComposicaoXmlNF3e.ExtrairElemento(xml, "protNF3e");
                var versao = ret.protNF3e.versao ?? _configuracao.VersaoLeiaute;
                return new RetornoAutorizacaoNF3e(xmlEnvio, xml, ret, ComposicaoXmlNF3e.MontarNf3eProc(xmlEnvio, protXml, versao));
            });
        }

        /// <summary>
        /// Processa a resposta da SEFAZ sem perdê-la: qualquer erro ao desserializar o retorno, extrair o protocolo
        /// ou montar o XML de distribuição vira <see cref="RetornoNaoProcessadoNF3eException"/>, que carrega o XML
        /// enviado e o devolvido. O documento pode já estar autorizado ou registrado na SEFAZ, e o chamador precisa
        /// da resposta bruta para gravá-la.
        /// </summary>
        private static T ProcessarRetorno<T>(string xmlEnvio, string retornoXml, Func<string, T> processar)
        {
            try
            {
                return processar(retornoXml);
            }
            catch (Exception ex)
            {
                throw new RetornoNaoProcessadoNF3eException(xmlEnvio, retornoXml, ex);
            }
        }

        private INF3eServicoWsdl CriarCliente(ServicoNF3e servico, UrlNF3e urls)
        {
            ExigirCertificado();
            string url;
            ContratoSoapNF3e contrato;
            switch (servico)
            {
                case ServicoNF3e.Recepcao: url = urls.NF3eRecepcao; contrato = urls.ContratoRecepcao; break;
                case ServicoNF3e.Consulta: url = urls.NF3eConsulta; contrato = urls.ContratoConsulta; break;
                case ServicoNF3e.StatusServico: url = urls.NF3eStatusServico; contrato = urls.ContratoStatusServico; break;
                default: url = urls.NF3eRecepcaoEvento; contrato = urls.ContratoRecepcaoEvento; break;
            }

            var configuracaoWsdl = new WsdlConfiguracao
            {
                Url = url,
                CertificadoDigital = _configuracao.Certificado,
                TimeOut = _configuracao.TimeOut,
                Versao = _configuracao.VersaoLeiaute,
                CodigoIbgeEstado = ((int)_configuracao.cUF).ToString(CultureInfo.InvariantCulture)
            };
            return _wsdlFactory.Criar(servico, configuracaoWsdl, contrato);
        }

        private void Validar(string xml)
        {
            if (_configuracao.ValidarSchemas)
                _validador.ValidarOuLancar(xml);
        }

        private void ExigirCertificado()
        {
            if (_configuracao.Certificado == null)
                throw new InvalidOperationException("O certificado digital do emitente deve ser informado na configuração da NF3e.");
        }

        private static Estado ObterUfDaChave(string chave)
        {
            int codigo;
            if (chave == null || chave.Length < 2 || !int.TryParse(chave.Substring(0, 2), NumberStyles.None, CultureInfo.InvariantCulture, out codigo) || !Enum.IsDefined(typeof(Estado), codigo))
                throw new ArgumentException("A chave de acesso não começa com um código de UF válido.", nameof(chave));
            return (Estado)codigo;
        }

        private static XmlDocument CarregarXml(string xml)
        {
            var configuracao = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            var documento = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
            using (var leitor = XmlReader.Create(new System.IO.StringReader(xml), configuracao))
            {
                documento.Load(leitor);
            }
            return documento;
        }
    }
}
