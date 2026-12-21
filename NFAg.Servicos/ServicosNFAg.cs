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
using NFAg.Classes.Flags;
using NFAg.Classes.Informacoes;
using NFAg.Classes.Servicos;
using NFAg.Classes.Servicos.Autorizacao;
using NFAg.Classes.Servicos.Consulta;
using NFAg.Classes.Servicos.Evento;
using NFAg.Classes.Tributacao;
using NFAg.Classes.Servicos.Status;
using NFAg.Servicos.Configuracao;
using NFAg.Servicos.Retornos;
using NFAg.Servicos.Wsdl;
using NFAg.Utils.Enderecos;
using NFAg.Utils.Extensoes;
using NFAg.Utils.Validacao;
using NFAg.Utils.Xml;
using NFAg.Wsdl.Servicos;
using NFAgDocumento = NFAg.Classes.NFAg;

namespace NFAg.Servicos
{
    /// <summary>
    /// Implementação da fachada de serviços da NFAg.
    /// </summary>
    /// <remarks>
    /// <para>Fluxo da autorização (MOC NFAg, Visão Geral 1.00l, §4.2 "Serviço de Recepção NFAg"): a NFAg é assinada, validada contra o schema,
    /// compactada (GZip + Base64) e enviada ao NFAgRecepcao, que responde de forma síncrona com <c>retNFAg</c>.</para>
    /// <para>A biblioteca não altera nem calcula valores: preenche somente o que o MOC atribui ao emissor do XML
    /// (Id/cDV da chave, QR Code e assinatura).</para>
    /// </remarks>
    public sealed class ServicosNFAg : IServicosNFAg
    {
        private readonly ConfiguracaoServicoNFAg _configuracao;
        private readonly INFAgWsdlFactory _wsdlFactory;
        private readonly ValidadorSchemaNFAg _validador;

        /// <summary>
        /// Cria a fachada com a configuração e, opcionalmente, outra fábrica de clientes SOAP.
        /// </summary>
        /// <param name="configuracao">Configuração (UF, ambiente, certificado, timeout).</param>
        /// <param name="wsdlFactory">Fábrica de clientes SOAP; <c>null</c> usa <see cref="NFAgWsdlFactory"/>.</param>
        public ServicosNFAg(ConfiguracaoServicoNFAg configuracao, INFAgWsdlFactory wsdlFactory = null)
        {
            if (configuracao == null) throw new ArgumentNullException(nameof(configuracao));
            _configuracao = configuracao;
            _wsdlFactory = wsdlFactory ?? new NFAgWsdlFactory();
            _validador = new ValidadorSchemaNFAg(configuracao.DiretorioSchemas);
        }

        /// <inheritdoc />
        public string Preparar(NFAgDocumento nfag)
        {
            if (nfag == null || nfag.infNFAg == null || nfag.infNFAg.ide == null)
                throw new ArgumentException("A NFAg precisa do grupo infNFAg/ide.", nameof(nfag));
            ExigirCertificado();

            if (string.IsNullOrEmpty(nfag.infNFAg.versao))
                nfag.infNFAg.versao = _configuracao.VersaoLeiaute;

            var ide = nfag.infNFAg.ide;
            nfag.GerarChave();
            nfag.AdicionarQrCode(_configuracao.ObterUrls(ide.cUF, ide.tpAmb).QrCode, _configuracao.Certificado);
            nfag.Assinar(_configuracao.Certificado);

            var xml = nfag.ObterXmlString();
            Validar(xml);
            return xml;
        }

        /// <inheritdoc />
        public RetornoAutorizacaoNFAg Autorizar(NFAgDocumento nfag)
        {
            var xml = Preparar(nfag);
            var ide = nfag.infNFAg.ide;
            var cliente = CriarCliente(ServicoNFAg.Recepcao, _configuracao.ObterUrls(ide.cUF, ide.tpAmb));
            var retorno = cliente.Executar(CarregarXml(xml));
            return MontarRetornoAutorizacao(xml, retorno.OuterXml);
        }

        /// <inheritdoc />
        public async Task<RetornoAutorizacaoNFAg> AutorizarAsync(NFAgDocumento nfag)
        {
            var xml = Preparar(nfag);
            var ide = nfag.infNFAg.ide;
            return await EnviarAsync(xml, ide.cUF, ide.tpAmb).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<RetornoAutorizacaoNFAg> EnviarXmlAssinadoAsync(string xmlNFAgAssinada)
        {
            Validar(xmlNFAgAssinada);
            var nfag = ExtNFAg.CarregarDeXmlString(xmlNFAgAssinada);
            var ide = nfag.infNFAg.ide;
            return await EnviarAsync(xmlNFAgAssinada, ide.cUF, ide.tpAmb).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<RetornoServicoNFAg<RetConsSitNFAg>> ConsultarSituacaoAsync(string chave)
        {
            if (chave == null || chave.Length != 44) throw new ArgumentException("A chave de acesso da NFAg deve ter 44 caracteres.", nameof(chave));

            var uf = ObterUfDaChave(chave);
            var consulta = new ConsSitNFAg { versao = _configuracao.VersaoLeiaute, tpAmb = _configuracao.tpAmb, chNFAg = chave };
            var xml = FuncoesXml.ClasseParaXmlString(consulta);
            Validar(xml);

            var cliente = CriarCliente(ServicoNFAg.Consulta, _configuracao.ObterUrls(uf, _configuracao.tpAmb));
            var retorno = await cliente.ExecutarAsync(CarregarXml(xml)).ConfigureAwait(false);
            return new RetornoServicoNFAg<RetConsSitNFAg>(xml, retorno.OuterXml, FuncoesXml.XmlStringParaClasse<RetConsSitNFAg>(retorno.OuterXml));
        }

        /// <inheritdoc />
        public async Task<RetornoServicoNFAg<RetConsStatServNFAg>> ConsultarStatusServicoAsync()
        {
            var consulta = new ConsStatServNFAg { versao = _configuracao.VersaoLeiaute, tpAmb = _configuracao.tpAmb };
            var xml = FuncoesXml.ClasseParaXmlString(consulta);
            Validar(xml);

            var cliente = CriarCliente(ServicoNFAg.StatusServico, _configuracao.ObterUrls(_configuracao.cUF, _configuracao.tpAmb));
            var retorno = await cliente.ExecutarAsync(CarregarXml(xml)).ConfigureAwait(false);
            return new RetornoServicoNFAg<RetConsStatServNFAg>(xml, retorno.OuterXml, FuncoesXml.XmlStringParaClasse<RetConsStatServNFAg>(retorno.OuterXml));
        }

        /// <inheritdoc />
        public async Task<RetornoEventoNFAg> EnviarEventoAsync(EventoNFAg evento)
        {
            if (evento == null || evento.infEvento == null) throw new ArgumentNullException(nameof(evento));
            ExigirCertificado();

            if (string.IsNullOrEmpty(evento.versao)) evento.versao = _configuracao.VersaoLeiaute;
            evento.GerarId();
            evento.Assinar(_configuracao.Certificado);

            var xml = evento.ObterXmlString();
            Validar(xml);

            var uf = ObterUfDaChave(evento.infEvento.chNFAg);
            var cliente = CriarCliente(ServicoNFAg.RecepcaoEvento, _configuracao.ObterUrls(uf, evento.infEvento.tpAmb));
            var retorno = await cliente.ExecutarAsync(CarregarXml(xml)).ConfigureAwait(false);

            return ProcessarRetorno(xml, retorno.OuterXml, retornoXml =>
            {
                var ret = FuncoesXml.XmlStringParaClasse<RetEventoNFAg>(retornoXml);
                var resultado = new RetornoEventoNFAg(xml, retornoXml, ret, null);
                return resultado.Registrado
                    ? new RetornoEventoNFAg(xml, retornoXml, ret, ComposicaoXmlNFAg.MontarProcEvento(xml, retornoXml, evento.versao))
                    : resultado;
            });
        }

        /// <inheritdoc />
        public Task<RetornoEventoNFAg> CancelarAsync(string chave, string cnpjAutor, string nProt, string xJust, DateTimeOffset? dhEvento = null, int nSeqEvento = 1, string cnpjPAA = null)
        {
            return EnviarEventoAsync(MontarEvento(chave, cnpjAutor, TipoEventoNFAg.Cancelamento, nSeqEvento, dhEvento,
                new EvCancNFAg { nProt = nProt, xJust = xJust }, cnpjPAA));
        }

        /// <inheritdoc />
        public Task<RetornoEventoNFAg> VincularPagamentoAsync(string chave, string cnpjAutor, string nProt, PagamentoRTC pagamento, int nSeqEvento = 1, DateTimeOffset? dhEvento = null, string cnpjPAA = null)
        {
            if (pagamento == null) throw new ArgumentNullException(nameof(pagamento));

            return EnviarEventoAsync(MontarEvento(chave, cnpjAutor, TipoEventoNFAg.VinculacaoPagamento, nSeqEvento, dhEvento,
                new EvVincPgto { nProt = nProt, pgto = pagamento }, cnpjPAA));
        }

        /// <inheritdoc />
        public Task<RetornoEventoNFAg> CancelarVinculacaoPagamentoAsync(string chave, string cnpjAutor, string nProt, string nProtVincPgto, int nSeqEvento = 1, DateTimeOffset? dhEvento = null, string cnpjPAA = null)
        {
            return EnviarEventoAsync(MontarEvento(chave, cnpjAutor, TipoEventoNFAg.CancelamentoVinculacaoPagamento, nSeqEvento, dhEvento,
                new EvCancVincPgto { nProt = nProt, nProtVincPgto = nProtVincPgto }, cnpjPAA));
        }

        private EventoNFAg MontarEvento(string chave, string cnpjAutor, TipoEventoNFAg tipo, int nSeqEvento, DateTimeOffset? dhEvento, DetalheEventoNFAg detalhe, string cnpjPAA)
        {
            if (chave == null || chave.Length != 44) throw new ArgumentException("A chave de acesso da NFAg deve ter 44 caracteres.", nameof(chave));

            return new EventoNFAg
            {
                versao = _configuracao.VersaoLeiaute,
                infEvento = new InfEventoNFAg
                {
                    // Regra K02 (MOC VG §5): o órgão de recepção é a UF autorizadora, isto é, a UF do emitente (cUF da chave).
                    cOrgao = chave.Substring(0, 2),
                    tpAmb = _configuracao.tpAmb,
                    CNPJ = cnpjAutor,
                    chNFAg = chave,
                    dhEvento = dhEvento ?? DateTimeOffset.Now,
                    TipoEvento = tipo,
                    nSeqEvento = nSeqEvento,
                    detEvento = new DetEventoNFAg
                    {
                        versaoEvento = _configuracao.VersaoLeiaute,
                        Evento = detalhe
                    },
                    // Regras K17/K18 (MOC VG §5): infPAA vai no evento quando a NFAg é faturada por terceiro (tpFat = 2).
                    infPAA = string.IsNullOrWhiteSpace(cnpjPAA) ? null : new InfPAANFAg { CNPJPAA = cnpjPAA }
                }
            };
        }

        /// <summary>
        /// Não há recursos não gerenciados próprios; o certificado pertence a quem criou a configuração.
        /// </summary>
        public void Dispose()
        {
        }

        private async Task<RetornoAutorizacaoNFAg> EnviarAsync(string xml, Estado uf, TipoAmbiente ambiente)
        {
            var cliente = CriarCliente(ServicoNFAg.Recepcao, _configuracao.ObterUrls(uf, ambiente));
            var retorno = await cliente.ExecutarAsync(CarregarXml(xml)).ConfigureAwait(false);
            return MontarRetornoAutorizacao(xml, retorno.OuterXml);
        }

        private RetornoAutorizacaoNFAg MontarRetornoAutorizacao(string xmlEnvio, string retornoXml)
        {
            return ProcessarRetorno(xmlEnvio, retornoXml, xml =>
            {
                var ret = FuncoesXml.XmlStringParaClasse<RetNFAg>(xml);
                var parcial = new RetornoAutorizacaoNFAg(xmlEnvio, xml, ret, null);
                if (!parcial.Autorizada)
                    return parcial;

                var protXml = ComposicaoXmlNFAg.ExtrairElemento(xml, "protNFAg");
                var versao = ret.protNFAg.versao ?? _configuracao.VersaoLeiaute;
                return new RetornoAutorizacaoNFAg(xmlEnvio, xml, ret, ComposicaoXmlNFAg.MontarNFAgProc(xmlEnvio, protXml, versao));
            });
        }

        /// <summary>
        /// Processa a resposta da SEFAZ sem perdê-la: qualquer erro ao desserializar o retorno, extrair o protocolo
        /// ou montar o XML de distribuição vira <see cref="RetornoNaoProcessadoNFAgException"/>, que carrega o XML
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
                throw new RetornoNaoProcessadoNFAgException(xmlEnvio, retornoXml, ex);
            }
        }

        private INFAgServicoWsdl CriarCliente(ServicoNFAg servico, UrlNFAg urls)
        {
            ExigirCertificado();
            string url;
            ContratoSoapNFAg contrato;
            switch (servico)
            {
                case ServicoNFAg.Recepcao: url = urls.NFAgRecepcao; contrato = urls.ContratoRecepcao; break;
                case ServicoNFAg.Consulta: url = urls.NFAgConsulta; contrato = urls.ContratoConsulta; break;
                case ServicoNFAg.StatusServico: url = urls.NFAgStatusServico; contrato = urls.ContratoStatusServico; break;
                default: url = urls.NFAgRecepcaoEvento; contrato = urls.ContratoRecepcaoEvento; break;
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
                throw new InvalidOperationException("O certificado digital do emitente deve ser informado na configuração da NFAg.");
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
