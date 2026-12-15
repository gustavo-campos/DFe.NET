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
using System.Xml.Serialization;
using DFe.Classes.Entidades;
using NFCom.Classes.Formatacao;

namespace NFCom.Classes.Informacoes
{
    /// <summary>#145 - ICMSUFDest - Informações do ICMS de partilha com a UF destinatária.</summary>
    [Serializable]
    public class ICMSUFDest
    {
        /// <summary>#146 - cUFDest - Código da UF de destino (atributo; tabela do IBGE)</summary>
        [XmlAttribute("cUFDest")]
        public Estado cUFDest { get; set; }

        /// <summary>#147 - vBCUFDest - Valor da BC do ICMS na UF de destino (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vBCUFDest { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBCUFDest"/>.</summary>
        [XmlElement("vBCUFDest")]
        public string ProxyvBCUFDest
        {
            get { return FormatacaoDecimal.Formatar(vBCUFDest, 2, 2, "vBCUFDest"); }
            set { vBCUFDest = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#148 - pFCPUFDest - Percentual do ICMS relativo ao Fundo de Combate à pobreza (FCP) na UF de destino (TDec_0302)</summary>
        [XmlIgnore]
        public decimal pFCPUFDest { get; set; }

        /// <summary>Proxy de serialização de <see cref="pFCPUFDest"/>.</summary>
        [XmlElement("pFCPUFDest")]
        public string ProxypFCPUFDest
        {
            get { return FormatacaoDecimal.Formatar(pFCPUFDest, 2, 2, "pFCPUFDest"); }
            set { pFCPUFDest = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#149 - pICMSUFDest - Alíquota interna da UF de destino (TDec_0302)</summary>
        [XmlIgnore]
        public decimal pICMSUFDest { get; set; }

        /// <summary>Proxy de serialização de <see cref="pICMSUFDest"/>.</summary>
        [XmlElement("pICMSUFDest")]
        public string ProxypICMSUFDest
        {
            get { return FormatacaoDecimal.Formatar(pICMSUFDest, 2, 2, "pICMSUFDest"); }
            set { pICMSUFDest = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#150 - vFCPUFDest - Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) da UF de destino (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vFCPUFDest { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFCPUFDest"/>.</summary>
        [XmlElement("vFCPUFDest")]
        public string ProxyvFCPUFDest
        {
            get { return FormatacaoDecimal.Formatar(vFCPUFDest, 2, 2, "vFCPUFDest"); }
            set { vFCPUFDest = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#151 - vICMSUFDest - Valor do ICMS de partilha para a UF de destino (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vICMSUFDest { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSUFDest"/>.</summary>
        [XmlElement("vICMSUFDest")]
        public string ProxyvICMSUFDest
        {
            get { return FormatacaoDecimal.Formatar(vICMSUFDest, 2, 2, "vICMSUFDest"); }
            set { vICMSUFDest = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#152 - vICMSUFEmi - Valor do ICMS de partilha para a UF de emissão (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vICMSUFEmi { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSUFEmi"/>.</summary>
        [XmlElement("vICMSUFEmi")]
        public string ProxyvICMSUFEmi
        {
            get { return FormatacaoDecimal.Formatar(vICMSUFEmi, 2, 2, "vICMSUFEmi"); }
            set { vICMSUFEmi = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#153 - cBenefUFDest - Código de Benefício Fiscal na UF destino aplicado ao item (8 ou 10 posições; opcional)</summary>
        [XmlElement("cBenefUFDest")]
        public string cBenefUFDest { get; set; }
    }
}
