using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class changemenuminus : MonoBehaviour
{
    public TextMeshProUGUI scenariotext;
    public TextMeshProUGUI proceed;

    public void Start()
    {
        switch (LanguageSwap.Current)
        {
            case "PT": scenariotext.text = "Considerações para o cenário da experiência:\r\n\r\nAgregado familiar com 3 pessoas (2 adultos e 1 criança);\r\n\r\nMáquina de lavar roupa (3 vezes por semana) – 24 kWh/mês\r\n\r\nMáquina de lavar loiça (4 vezes por semana) – 32 kWh/mês\r\n\r\nBomba de calor ar-ar – 80 kWh/mês (média anual)\r\n\r\nVeículo elétrico (carregado 1,5 vezes por semana e 60 kWh por carregamento) – 360 kWh/mês\r\n\r\nOutros eletrodomésticos e equipamentos (frigorífico, dispositivos informáticos e iluminação) – 54 kWh/mês\r\n\r\nConsumo total mensal de eletricidade – 550 kWh\r\n\r\nTarifa média bi-horária, incluindo impostos e outras taxas (a tarifa simples é de 0,22 €/kWh)\r\n\r\nTarifa diurna – 0,26 €/kWh\r\n\r\nTarifa noturna – 0,15 €/kWh"; break;
            case "ES": scenariotext.text = "Consideraciones para el escenario de la experiencia:\r\n\r\nHogar con 3 personas (2 adultos y un niño);\r\n\r\nLavadora (3 veces por semana) – 24 kWh/mes.\r\n\r\nLavavajillas (4 veces por semana) – 32 kWh/mes.\r\n\r\nBomba de calor aire-aire – 80 kWh/mes (media anual).\r\n\r\nVehículo eléctrico (cargado 1,5  veces por semana y 60 kWh por carga) – 360 kWh/mes \r\n\r\nOtros electrodomésticos y equipos (frigorífico, dispositivos informáticos e iluminación) – 54 kWh/mes\r\n\r\nConsumo mensual total de electricidad – 550 kWh\r\n\r\nTarifa media diurna/nocturna, incluidos impuestos y otras tasas (la tarifa plana es de 0,22 €/kWh)\r\nTarifa diurna: 0,26 €/kWh\r\nTarifa nocturna: 0,15 €/kWh\r\n"; break;
            case "DE": scenariotext.text = "Überlegungen zum Szenario der Anwendung:\r\n\r\nHaushalt mit 3 Personen (2 Erwachsene und ein Kind)\r\n\r\nWaschmaschine (3-mal pro Woche) – 24 kWh/Monat\r\n\r\nGeschirrspüler (4-mal pro Woche) – 32 kWh/Monat\r\n\r\nLuft-Luft-Wärmepumpe – 80 kWh/Monat (jährlicher Durchschnitt)\r\n\r\nElektrofahrzeug (1,5-mal pro Woche geladen, 60 kWh pro Ladevorgang) – 360 kWh/Monat\r\n\r\nAndere Geräte und Ausstattung (Kühlschrank, IT-Geräte, Beleuchtung) – 54 kWh/Monat\r\n\r\nGesamter monatlicher Stromverbrauch – 550 kWh\r\n\r\nDurchschnittliche Tag-/Nacht-Tarife inkl. Steuern und sonstiger Gebühren (Pauschaltarif: 0,22 €/kWh)\r\nTagtarif – 0,26 €/kWh\r\nNachttarif – 0,15 €/kWh\r\n"; break;
            case "SK": scenariotext.text = "Základné výbery týkajúce sa zvoleného scenára:\r\n\r\nDomácnosť s 3 osobami (2 dospelí a jedno dieťa)\r\n\r\nPráčka (3-krát týždenne) – 24 kWh/mesiac\r\n\r\nUmývačka riadu (4-krát týždenne) – 32 kWh/mesiac\r\n\r\nTepelné čerpadlo A/A – 80 kWh/mesiac (ročný priemer)\r\n\r\nElektrické vozidlo (nabíjané 1,5-krát týždenne a 60 kWh na jedno nabitie) – 360 kWh/mesiac \r\n\r\nOstatné spotrebiče a zariadenia (chladnička, IT zariadenia a osvetlenie) – 54 kWh/mesiac\r\n\r\nCelková mesačná spotreba elektrickej energie – 550 kWh\r\n\r\nPriemerná denná/nočná tarifa vrátane daní a iných poplatkov (paušálna sadzba je 0,22 €/kWh)\r\nDenná sadzba – 0,26 €/kWh\r\nNočná sadzba – 0,15 €/kWh\r\n"; break;
            default: scenariotext.text = "Considerations for the experience's scenario:\r\n\r\nHousehold with 3 people (2 adults and one child);\r\n\r\nWashing machine (3 times per week) – 24 kWh/month\r\n\r\nDishwasher (4 times per week) - 32 kWh/month\r\n\r\nAir-to-air heat pump – 80 kWh/month (annual average)\r\n\r\nElectric vehicle (charged 1,5  times week and 60kWh per charge) – 360 kWh/month \r\n\r\nOther appliances and equipment (refrigerator, IT devices and lighting) – 54 kWh/month\r\n\r\nElectricity Total monthly  consumption – 550 kWh\r\n\r\nAverage Day/night tariff including taxes and other fees (flat tariff is 0,22€/kWh)\r\nDay tariff – 0,26€/kWh\r\nNight tariff – 0,15€/kWh\r\n"; break;
        }

        switch (LanguageSwap.Current)
        {
            case "PT": proceed.text = "Proceder"; break;
            case "ES": proceed.text = "Continuar"; break;
            case "DE": proceed.text = "Fortfahren"; break;
            case "SK": proceed.text = "Pokračovať"; break;
            default: proceed.text = "Proceed"; break;
        }
    }
}
