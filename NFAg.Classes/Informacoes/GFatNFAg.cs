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
using System.Xml.Serialization;

namespace NFAg.Classes.Informacoes
{
    /// <summary>gFat - Grupo de informações de controle da fatura (MOC Anexo I 1.00l, §3).</summary>
    /// <remarks>O XSD define a choice codDebAuto | (codBanco, codAgencia): informe somente um dos ramos.</remarks>
    [Serializable]
    public class GFatNFAg
    {
        /// <summary>#251 - CompetFat - Ano e mês de referência do faturamento (AAAAMM)</summary>
        [XmlElement("CompetFat")]
        public string CompetFat { get; set; }

        /// <summary>dVencFat - Data de vencimento da fatura (AAAA-MM-DD)</summary>
        [XmlIgnore]
        public DateTime dVencFat { get; set; }

        /// <summary>Proxy de serialização de <see cref="dVencFat"/>.</summary>
        [XmlElement("dVencFat")]
        public string ProxydVencFat
        {
            get { return dVencFat.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
            set { dVencFat = DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#253 - dApresFat - Data de apresentação da fatura (AAAA-MM-DD; opcional)</summary>
        [XmlIgnore]
        public DateTime? dApresFat { get; set; }

        /// <summary>Proxy de serialização de <see cref="dApresFat"/>.</summary>
        [XmlElement("dApresFat")]
        public string ProxydApresFat
        {
            get { return dApresFat.HasValue ? dApresFat.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null; }
            set { dApresFat = string.IsNullOrWhiteSpace(value) ? (DateTime?)null : DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#254 - dProxLeitura - Data prevista da próxima leitura (AAAA-MM-DD)</summary>
        [XmlIgnore]
        public DateTime dProxLeitura { get; set; }

        /// <summary>Proxy de serialização de <see cref="dProxLeitura"/>.</summary>
        [XmlElement("dProxLeitura")]
        public string ProxydProxLeitura
        {
            get { return dProxLeitura.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
            set { dProxLeitura = DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#255 - nFat - Número da fatura (1-20 dígitos; opcional)</summary>
        [XmlElement("nFat")]
        public string nFat { get; set; }

        /// <summary>#256 - codBarras - Linha digitável do código de barras (1-48 dígitos)</summary>
        [XmlElement("codBarras")]
        public string codBarras { get; set; }

        /// <summary>#257 - codDebAuto - Código de autorização de débito em conta (1-20 dígitos; choice com codBanco/codAgencia)</summary>
        [XmlElement("codDebAuto")]
        public string codDebAuto { get; set; }

        /// <summary>codBanco - Número do banco para débito em conta (3-5; choice com codDebAuto)</summary>
        [XmlElement("codBanco")]
        public string codBanco { get; set; }

        /// <summary>codAgencia - Número da agência bancária para débito em conta (1-10; choice com codDebAuto)</summary>
        [XmlElement("codAgencia")]
        public string codAgencia { get; set; }

        /// <summary>enderCorresp - Endereço de entrega da fatura, quando diferente do endereço do destinatário (TEndeEmi; opcional) (ver <see cref="EnderecoNFAg"/>)</summary>
        [XmlElement("enderCorresp")]
        public EnderecoNFAg enderCorresp { get; set; }

        /// <summary>#271 - gPIX - Grupo de informações do PIX (opcional) (ver <see cref="GPIXNFAg"/>)</summary>
        [XmlElement("gPIX")]
        public GPIXNFAg gPIX { get; set; }
    }
}
