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
using NFCom.Classes.Flags;
using NFCom.Classes.Servicos.Autorizacao;
using NFCom.Classes.Servicos.Consulta;
using NFCom.Classes.Servicos.Evento;
using NFCom.Classes.Servicos.Status;
using NFCom.Servicos.Configuracao;
using NFCom.Servicos.Retornos;
using NFCom.Servicos.Wsdl;
using NFCom.Utils.Enderecos;
using NFCom.Utils.Extensoes;
using NFCom.Utils.Validacao;
using NFCom.Utils.Xml;
using NFCom.Wsdl.Servicos;
using NFComDocumento = NFCom.Classes.NFCom;

namespace NFCom.Servicos
{
    /// <summary>
    /// Implementação da fachada de serviços da NFCom.
    /// </summary>
    /// <remarks>
    /// <para>Fluxo da autorização (MOC NFCom, Visão Geral §4.2): a NFCom é assinada, validada contra o schema,
    /// compactada (GZip + Base64) e enviada ao NFComRecepcao, que responde de forma síncrona com <c>retNFCom</c>.</para>
    /// <para>A biblioteca não altera nem calcula valores: preenche somente o que o MOC atribui ao emissor do XML
    /// (Id/cDV da chave, QR Code e assinatura).</para>
    /// </remarks>
    public sealed class ServicosNFCom : IServicosNFCom
    {
        private readonly ConfiguracaoServicoNFCom _configuracao;
        private readonly INFComWsdlFactory _wsdlFactory;
        private readonly ValidadorSchemaNFCom _validador;

        /// <summary>
        /// Cria a fachada com a configuração e, opcionalmente, outra fábrica de clientes SOAP.
        /// </summary>
        /// <param name="configuracao">Configuração (UF, ambiente, certificado, timeout).</param>
        /// <param name="wsdlFactory">Fábrica de clientes SOAP; <c>null</c> usa <see cref="NFComWsdlFactory"/>.</param>
        public ServicosNFCom(ConfiguracaoServicoNFCom configuracao, INFComWsdlFactory wsdlFactory = null)
        {
            if (configuracao == null) throw new ArgumentNullException(nameof(configuracao));
            _configuracao = configuracao;
            _wsdlFactory = wsdlFactory ?? new NFComWsdlFactory();
            _validador = new ValidadorSchemaNFCom(configuracao.DiretorioSchemas);
        }

        /// <inheritdoc />
        public string Preparar(NFComDocumento nfcom)
        {
            if (nfcom == null || nfcom.infNFCom == null || nfcom.infNFCom.ide == null)
                throw new ArgumentException("A NFCom precisa do grupo infNFCom/ide.", nameof(nfcom));
            ExigirCertificado();

            if (string.IsNullOrEmpty(nfcom.infNFCom.versao))
                nfcom.infNFCom.versao = _configuracao.VersaoLeiaute;

            var ide = nfcom.infNFCom.ide;
            nfcom.GerarChave();
            nfcom.AdicionarQrCode(_configuracao.ObterUrls(ide.cUF, ide.tpAmb).QrCode, _configuracao.Certificado);
            nfcom.Assinar(_configuracao.Certificado);

            var xml = nfcom.ObterXmlString();
            Validar(xml);
            return xml;
        }

        /// <inheritdoc />
        public RetornoAutorizacaoNFCom Autorizar(NFComDocumento nfcom)
        {
            var xml = Preparar(nfcom);
            var ide = nfcom.infNFCom.ide;
            var cliente = CriarCliente(ServicoNFCom.Recepcao, _configuracao.ObterUrls(ide.cUF, ide.tpAmb).NFComRecepcao);
            var retorno = cliente.Executar(CarregarXml(xml));
            return MontarRetornoAutorizacao(xml, retorno.OuterXml);
        }

        /// <inheritdoc />
        public async Task<RetornoAutorizacaoNFCom> AutorizarAsync(NFComDocumento nfcom)
        {
            var xml = Preparar(nfcom);
            var ide = nfcom.infNFCom.ide;
            return await EnviarAsync(xml, ide.cUF, ide.tpAmb).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<RetornoAutorizacaoNFCom> EnviarXmlAssinadoAsync(string xmlNFComAssinada)
        {
            Validar(xmlNFComAssinada);
            var nfcom = ExtNFCom.CarregarDeXmlString(xmlNFComAssinada);
            var ide = nfcom.infNFCom.ide;
            return await EnviarAsync(xmlNFComAssinada, ide.cUF, ide.tpAmb).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<RetornoServicoNFCom<RetConsSitNFCom>> ConsultarSituacaoAsync(string chave)
        {
            if (chave == null || chave.Length != 44) throw new ArgumentException("A chave de acesso da NFCom deve ter 44 caracteres.", nameof(chave));

            var uf = ObterUfDaChave(chave);
            var consulta = new ConsSitNFCom { versao = _configuracao.VersaoLeiaute, tpAmb = _configuracao.tpAmb, chNFCom = chave };
            var xml = FuncoesXml.ClasseParaXmlString(consulta);
            Validar(xml);

            var cliente = CriarCliente(ServicoNFCom.Consulta, _configuracao.ObterUrls(uf, _configuracao.tpAmb).NFComConsulta);
            var retorno = await cliente.ExecutarAsync(CarregarXml(xml)).ConfigureAwait(false);
            return new RetornoServicoNFCom<RetConsSitNFCom>(xml, retorno.OuterXml, FuncoesXml.XmlStringParaClasse<RetConsSitNFCom>(retorno.OuterXml));
        }

        /// <inheritdoc />
        public async Task<RetornoServicoNFCom<RetConsStatServNFCom>> ConsultarStatusServicoAsync()
        {
            var consulta = new ConsStatServNFCom { versao = _configuracao.VersaoLeiaute, tpAmb = _configuracao.tpAmb };
            var xml = FuncoesXml.ClasseParaXmlString(consulta);
            Validar(xml);

            var cliente = CriarCliente(ServicoNFCom.StatusServico, _configuracao.ObterUrls(_configuracao.cUF, _configuracao.tpAmb).NFComStatusServico);
            var retorno = await cliente.ExecutarAsync(CarregarXml(xml)).ConfigureAwait(false);
            return new RetornoServicoNFCom<RetConsStatServNFCom>(xml, retorno.OuterXml, FuncoesXml.XmlStringParaClasse<RetConsStatServNFCom>(retorno.OuterXml));
        }

        /// <inheritdoc />
        public async Task<RetornoEventoNFCom> EnviarEventoAsync(EventoNFCom evento)
        {
            if (evento == null || evento.infEvento == null) throw new ArgumentNullException(nameof(evento));
            ExigirCertificado();

            if (string.IsNullOrEmpty(evento.versao)) evento.versao = _configuracao.VersaoLeiaute;
            evento.GerarId();
            evento.Assinar(_configuracao.Certificado);

            var xml = evento.ObterXmlString();
            Validar(xml);

            var uf = ObterUfDaChave(evento.infEvento.chNFCom);
            var cliente = CriarCliente(ServicoNFCom.RecepcaoEvento, _configuracao.ObterUrls(uf, evento.infEvento.tpAmb).NFComRecepcaoEvento);
            var retorno = await cliente.ExecutarAsync(CarregarXml(xml)).ConfigureAwait(false);

            return ProcessarRetorno(xml, retorno.OuterXml, retornoXml =>
            {
                var ret = FuncoesXml.XmlStringParaClasse<RetEventoNFCom>(retornoXml);
                var resultado = new RetornoEventoNFCom(xml, retornoXml, ret, null);
                return resultado.Registrado
                    ? new RetornoEventoNFCom(xml, retornoXml, ret, ComposicaoXmlNFCom.MontarProcEvento(xml, retornoXml, evento.versao))
                    : resultado;
            });
        }

        /// <inheritdoc />
        public Task<RetornoEventoNFCom> CancelarAsync(string chave, string cnpjAutor, string nProt, string xJust, DateTimeOffset? dhEvento = null, int nSeqEvento = 1)
        {
            if (chave == null || chave.Length != 44) throw new ArgumentException("A chave de acesso da NFCom deve ter 44 caracteres.", nameof(chave));

            var evento = new EventoNFCom
            {
                versao = _configuracao.VersaoLeiaute,
                infEvento = new InfEventoNFCom
                {
                    // Regra K02 (MOC VG §4.5): o órgão de recepção é a UF autorizadora, isto é, a UF do emitente (cUF da chave).
                    cOrgao = chave.Substring(0, 2),
                    tpAmb = _configuracao.tpAmb,
                    CNPJ = cnpjAutor,
                    chNFCom = chave,
                    dhEvento = dhEvento ?? DateTimeOffset.Now,
                    TipoEvento = TipoEventoNFCom.Cancelamento,
                    nSeqEvento = nSeqEvento,
                    detEvento = new DetEventoNFCom
                    {
                        versaoEvento = _configuracao.VersaoLeiaute,
                        Evento = new EvCancNFCom { nProt = nProt, xJust = xJust }
                    }
                }
            };

            return EnviarEventoAsync(evento);
        }

        /// <summary>
        /// Não há recursos não gerenciados próprios; o certificado pertence a quem criou a configuração.
        /// </summary>
        public void Dispose()
        {
        }

        private async Task<RetornoAutorizacaoNFCom> EnviarAsync(string xml, Estado uf, TipoAmbiente ambiente)
        {
            var cliente = CriarCliente(ServicoNFCom.Recepcao, _configuracao.ObterUrls(uf, ambiente).NFComRecepcao);
            var retorno = await cliente.ExecutarAsync(CarregarXml(xml)).ConfigureAwait(false);
            return MontarRetornoAutorizacao(xml, retorno.OuterXml);
        }

        private RetornoAutorizacaoNFCom MontarRetornoAutorizacao(string xmlEnvio, string retornoXml)
        {
            return ProcessarRetorno(xmlEnvio, retornoXml, xml =>
            {
                var ret = FuncoesXml.XmlStringParaClasse<RetNFCom>(xml);
                var parcial = new RetornoAutorizacaoNFCom(xmlEnvio, xml, ret, null);
                if (!parcial.Autorizada)
                    return parcial;

                var protXml = ComposicaoXmlNFCom.ExtrairElemento(xml, "protNFCom");
                var versao = ret.protNFCom.versao ?? _configuracao.VersaoLeiaute;
                return new RetornoAutorizacaoNFCom(xmlEnvio, xml, ret, ComposicaoXmlNFCom.MontarNfcomProc(xmlEnvio, protXml, versao));
            });
        }

        /// <summary>
        /// Processa a resposta da SEFAZ sem perdê-la: qualquer erro ao desserializar o retorno, extrair o protocolo
        /// ou montar o XML de distribuição vira <see cref="RetornoNaoProcessadoNFComException"/>, que carrega o XML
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
                throw new RetornoNaoProcessadoNFComException(xmlEnvio, retornoXml, ex);
            }
        }

        private INFComServicoWsdl CriarCliente(ServicoNFCom servico, string url)
        {
            ExigirCertificado();
            var configuracaoWsdl = new WsdlConfiguracao
            {
                Url = url,
                CertificadoDigital = _configuracao.Certificado,
                TimeOut = _configuracao.TimeOut,
                Versao = _configuracao.VersaoLeiaute,
                CodigoIbgeEstado = ((int)_configuracao.cUF).ToString(CultureInfo.InvariantCulture)
            };
            return _wsdlFactory.Criar(servico, configuracaoWsdl);
        }

        private void Validar(string xml)
        {
            if (_configuracao.ValidarSchemas)
                _validador.ValidarOuLancar(xml);
        }

        private void ExigirCertificado()
        {
            if (_configuracao.Certificado == null)
                throw new InvalidOperationException("O certificado digital do emitente deve ser informado na configuração da NFCom.");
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
