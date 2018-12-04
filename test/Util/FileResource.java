package Util;
import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.nio.charset.Charset;
import java.util.stream.Collectors;
import java.util.stream.Stream;

import org.junit.rules.ExternalResource;

public class FileResource extends ExternalResource
{
    String path;
    InputStream stream;

    public FileResource(String path)
    {
        this.path = path;
    }
    
    public String[] getContent() throws IOException
    {
        return getContent("utf-8");
    }

    public String[] getContent(String charSet) throws IOException
    {
        try(var isr = new InputStreamReader(stream, Charset.forName(charSet));
            var br = new BufferedReader(isr))
        {
            return br.lines().toArray(size -> new String[size]);
        }
    }

    @Override
    protected void before() throws Throwable
    {
        super.before();
        stream = getClass().getResourceAsStream(path);
    }

    @Override
    protected void after()
    {
        try
        {
            stream.close();
        }
        catch (IOException e)
        {
            // ignore
        }
        super.after();
    }
}