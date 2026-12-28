package com.nhom13.quanlymuontra;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertTrue;

import java.io.File;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.Map;
import java.util.Set;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import javax.xml.parsers.DocumentBuilderFactory;
import org.junit.Test;
import org.w3c.dom.Document;
import org.w3c.dom.Element;
import org.w3c.dom.NodeList;

public class StringsConsistencyTest {

    private static final Pattern PLACEHOLDER = Pattern.compile("%\\d+\\$[sd]");

    @Test
    public void valuesEn_CoDuKhoaVaPlaceholderKhopValuesVi() throws Exception {
        Map<String, String> vi = docStrings("src/main/res/values/strings.xml", true);
        Map<String, String> en = docStrings("src/main/res/values-en/strings.xml", false);

        assertEquals("Số khóa thiếu trong values-en", vi.keySet(), en.keySet());
        for (Map.Entry<String, String> entry : vi.entrySet()) {
            String key = entry.getKey();
            assertEquals(
                    "Placeholder lệch ở khóa " + key,
                    layPlaceholder(entry.getValue()),
                    layPlaceholder(en.get(key)));
        }
        assertTrue(vi.size() > 100);
    }

    private static Set<String> layPlaceholder(String text) {
        Set<String> ketQua = new LinkedHashSet<>();
        Matcher matcher = PLACEHOLDER.matcher(text);
        while (matcher.find()) {
            ketQua.add(matcher.group());
        }
        return ketQua;
    }

    private static Map<String, String> docStrings(String path, boolean boQuaKhongDich)
            throws Exception {
        File file = new File(path);
        Document doc = DocumentBuilderFactory.newInstance().newDocumentBuilder().parse(file);
        NodeList nodes = doc.getElementsByTagName("string");
        Map<String, String> map = new LinkedHashMap<>();
        for (int i = 0; i < nodes.getLength(); i++) {
            Element el = (Element) nodes.item(i);
            if (boQuaKhongDich && "false".equals(el.getAttribute("translatable"))) {
                continue;
            }
            map.put(el.getAttribute("name"), el.getTextContent());
        }
        return map;
    }
}
