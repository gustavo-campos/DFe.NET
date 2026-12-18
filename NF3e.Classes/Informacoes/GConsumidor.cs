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
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NF3e.Classes.Flags;
using NF3e.Classes.Formatacao;

namespace NF3e.Classes.Informacoes
{
    /// <summary>#93 - gConsumidor - Grupo de informações dos consumidores participantes do SCEE.</summary>
    /// <remarks>
    /// O leiaute repete os pares (enerAloc, tpPosTar) e (enerInjet, tpPosTarInjet) intercalados,
    /// o que o <see cref="XmlSerializer"/> não representa com listas simples. Por isso a classe
    /// implementa <see cref="IXmlSerializable"/> e escreve cada par na ordem do schema.
    /// </remarks>
    [Serializable]
    public class GConsumidor : IXmlSerializable
    {
        private const string Ns = "http://www.portalfiscal.inf.br/nf3e";

        /// <summary>#94 - idAcessGer - Identificação da unidade consumidora geradora (2-20)</summary>
        public string idAcessGer { get; set; }

        /// <summary>#95 - vPotInst - Potência instalada em kW (TDec_0503)</summary>
        public decimal vPotInst { get; set; }

        /// <summary>tpFonteEnergia - Tipo da fonte de energia</summary>
        public FonteEnergia tpFonteEnergia { get; set; }

        /// <summary>#96/#97 - enerAloc + tpPosTar - Energia alocada por posto tarifário (1-n)</summary>
        public List<EnergiaPostoTarifario> EnergiaAlocada { get; set; } = new List<EnergiaPostoTarifario>();

        /// <summary>enerInjet + tpPosTarInjet - Energia injetada por posto tarifário (0-n; NT 2025.001 v1.14a, seção 10)</summary>
        public List<EnergiaPostoTarifario> EnergiaInjetada { get; set; } = new List<EnergiaPostoTarifario>();

        /// <summary>Não usado: o schema é validado pelo validador da NF3e.</summary>
        /// <returns>Sempre <c>null</c>.</returns>
        public XmlSchema GetSchema()
        {
            return null;
        }

        /// <summary>Lê o grupo gConsumidor do XML.</summary>
        /// <param name="reader">Leitor posicionado no elemento gConsumidor.</param>
        public void ReadXml(XmlReader reader)
        {
            EnergiaAlocada = new List<EnergiaPostoTarifario>();
            EnergiaInjetada = new List<EnergiaPostoTarifario>();
            if (reader.IsEmptyElement)
            {
                reader.Read();
                return;
            }

            reader.ReadStartElement();
            reader.MoveToContent();
            while (reader.NodeType == XmlNodeType.Element)
            {
                var nome = reader.LocalName;
                var valor = reader.ReadElementContentAsString();
                switch (nome)
                {
                    case "idAcessGer": idAcessGer = valor; break;
                    case "vPotInst": vPotInst = FormatacaoDecimal.Ler(valor); break;
                    case "tpFonteEnergia": tpFonteEnergia = (FonteEnergia)int.Parse(valor, CultureInfo.InvariantCulture); break;
                    case "enerAloc": EnergiaAlocada.Add(new EnergiaPostoTarifario { Energia = FormatacaoDecimal.Ler(valor) }); break;
                    case "tpPosTar": EnergiaAlocada[EnergiaAlocada.Count - 1].tpPosTar = (PostoTarifario)int.Parse(valor, CultureInfo.InvariantCulture); break;
                    case "enerInjet": EnergiaInjetada.Add(new EnergiaPostoTarifario { Energia = FormatacaoDecimal.Ler(valor) }); break;
                    case "tpPosTarInjet": EnergiaInjetada[EnergiaInjetada.Count - 1].tpPosTar = (PostoTarifario)int.Parse(valor, CultureInfo.InvariantCulture); break;
                }

                reader.MoveToContent();
            }

            reader.ReadEndElement();
        }

        /// <summary>Escreve o grupo gConsumidor na ordem do schema.</summary>
        /// <param name="writer">Escritor posicionado dentro do elemento gConsumidor.</param>
        public void WriteXml(XmlWriter writer)
        {
            writer.WriteElementString("idAcessGer", Ns, idAcessGer);
            writer.WriteElementString("vPotInst", Ns, FormatacaoDecimal.Formatar(vPotInst, 3, 3, "vPotInst"));
            writer.WriteElementString("tpFonteEnergia", Ns, ((int)tpFonteEnergia).ToString(CultureInfo.InvariantCulture));
            foreach (var item in EnergiaAlocada ?? new List<EnergiaPostoTarifario>())
            {
                writer.WriteElementString("enerAloc", Ns, FormatacaoDecimal.Formatar(item.Energia, 3, 3, "enerAloc"));
                writer.WriteElementString("tpPosTar", Ns, ((int)item.tpPosTar).ToString(CultureInfo.InvariantCulture));
            }

            foreach (var item in EnergiaInjetada ?? new List<EnergiaPostoTarifario>())
            {
                writer.WriteElementString("enerInjet", Ns, FormatacaoDecimal.Formatar(item.Energia, 3, 3, "enerInjet"));
                writer.WriteElementString("tpPosTarInjet", Ns, ((int)item.tpPosTar).ToString(CultureInfo.InvariantCulture));
            }
        }
    }

    /// <summary>Par energia (kWh, TDec_0803) e posto tarifário usado em <see cref="GConsumidor"/>.</summary>
    [Serializable]
    public class EnergiaPostoTarifario
    {
        /// <summary>enerAloc / enerInjet - Energia em kWh (TDec_0803: até 8 inteiras e 3 decimais)</summary>
        public decimal Energia { get; set; }

        /// <summary>tpPosTar / tpPosTarInjet - Posto tarifário da energia</summary>
        public PostoTarifario tpPosTar { get; set; }
    }
}
