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
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Serialization;
using DFe.Classes.Entidades;
using NFCom.Classes.Flags;

namespace NFCom.Classes.Informacoes
{
    /// <summary>#61 - assinante - Dados do assinante.</summary>
    [Serializable]
    public class AssinanteNFCom
    {
        /// <summary>#62 - iCodAssinante - Código único de Identificação do assinante (1-30, ampliado pela NT 2023.001 v1.01)</summary>
        [XmlElement("iCodAssinante")]
        public string iCodAssinante { get; set; }

        /// <summary>#63 - tpAssinante - Tipo de assinante</summary>
        [XmlElement("tpAssinante")]
        public TipoAssinanteNFCom tpAssinante { get; set; }

        /// <summary>#64 - tpServUtil - Tipo de serviço utilizado</summary>
        [XmlElement("tpServUtil")]
        public TipoServicoUtilizadoNFCom tpServUtil { get; set; }

        /// <summary>#65 - nContrato - Número do Contrato do assinante (opcional)</summary>
        [XmlElement("nContrato")]
        public string nContrato { get; set; }

        /// <summary>#66 - dContratoIni - Data de início do contrato (AAAA-MM-DD; opcional)</summary>
        [XmlIgnore]
        public DateTime? dContratoIni { get; set; }

        /// <summary>Proxy de serialização de <see cref="dContratoIni"/>.</summary>
        [XmlElement("dContratoIni")]
        public string ProxydContratoIni
        {
            get { return dContratoIni.HasValue ? dContratoIni.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null; }
            set { dContratoIni = string.IsNullOrWhiteSpace(value) ? (DateTime?)null : DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#67 - dContratoFim - Data de término do contrato (AAAA-MM-DD; opcional)</summary>
        [XmlIgnore]
        public DateTime? dContratoFim { get; set; }

        /// <summary>Proxy de serialização de <see cref="dContratoFim"/>.</summary>
        [XmlElement("dContratoFim")]
        public string ProxydContratoFim
        {
            get { return dContratoFim.HasValue ? dContratoFim.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null; }
            set { dContratoFim = string.IsNullOrWhiteSpace(value) ? (DateTime?)null : DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#69 - NroTermPrinc - Número do Terminal Principal do serviço contratado (sequência XML opcional #68 com cUFPrinc e cMunPrinc; plano corporativo, familiar ou similar)</summary>
        [XmlElement("NroTermPrinc")]
        public string NroTermPrinc { get; set; }

        /// <summary>#70 - cUFPrinc - Código da UF de habilitação do terminal principal (tabela do IBGE; tag "cUF" no MOC 1.00a, renomeada pela NT 2023.001 v1.01; obrigatória junto com NroTermPrinc)</summary>
        [XmlElement("cUFPrinc")]
        public Estado? cUFPrinc { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="cUFPrinc"/> deve ser serializado.</summary>
        public bool cUFPrincSpecified { get { return cUFPrinc.HasValue; } }

        /// <summary>cMunPrinc - Código do município do terminal principal (opcional; usado na apuração do IBS/CBS para determinar o destino; NT 2026.004 v1.02 seção 7, sem nº no MOC)</summary>
        [XmlElement("cMunPrinc")]
        public string cMunPrinc { get; set; }

        /// <summary>#71 - Sequência XML (0-n) dos terminais adicionais do contrato: pares NroTermAdic (#72) / cUFAdic (#73) (ver <see cref="TerminalAdicional"/>).</summary>
        [XmlIgnore]
        public List<TerminalAdicional> TermAdic { get; set; }

        /// <summary>
        /// Proxy de serialização de <see cref="TermAdic"/>: o XSD define uma sequência repetida
        /// (NroTermAdic, cUFAdic) sem grupo pai, por isso os pares são escritos intercalados.
        /// </summary>
        [XmlElement("NroTermAdic", typeof(string))]
        [XmlElement("cUFAdic", typeof(Estado))]
        public object[] ProxyTermAdic
        {
            get
            {
                if (TermAdic == null || TermAdic.Count == 0)
                    return null;

                var itens = new List<object>();
                foreach (var terminal in TermAdic)
                {
                    itens.Add(terminal.NroTermAdic);
                    itens.Add(terminal.cUFAdic);
                }

                return itens.ToArray();
            }
            set
            {
                if (value == null)
                {
                    TermAdic = null;
                    return;
                }

                var lista = new List<TerminalAdicional>();
                TerminalAdicional atual = null;
                foreach (var item in value)
                {
                    if (item is string)
                    {
                        atual = new TerminalAdicional { NroTermAdic = (string)item };
                        lista.Add(atual);
                    }
                    else if (item is Estado && atual != null)
                    {
                        atual.cUFAdic = (Estado)item;
                    }
                }

                TermAdic = lista;
            }
        }
    }
}
