/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package Day02;

import Util.FileResource;
import java.io.IOException;
import org.junit.Assert;
import org.junit.Test;
import org.junit.Rule;

/**
 *
 * @author Roberto
 */
public class ChecksumCalculatorTest {
    
    @Rule
    public FileResource input = new FileResource("/Day02/input.txt");

    @Test
    public void testFirstExample() {
        
        var solver = new Solver();
        var result = solver.First(new String[]{
            "abcdef",
            "bababc",
            "abbcde",
            "abcccd",
            "aabcdd",
            "abcdee",
            "ababab",
        });
        
        Assert.assertEquals(12, result);
    }
    
    @Test
    public void testFirstInput() throws IOException {
        
        var solver = new Solver();
        var result = solver.First(input.getContent());
        
        System.out.println(result);
        Assert.assertEquals(8398, result);
    }
    
    @Test
    public void testSecondExample() {
        
        var solver = new Solver();
        var result = solver.Second(new String[]{
            "abcde",
            "fghij",
            "klmno",
            "pqrst",
            "fguij",
            "axcye",
            "wvxyz",
        });
        
        Assert.assertEquals("fgij", result);
    }
    
    @Test
    public void testSecondInput() throws IOException{
        
        var solver = new Solver();
        var result = solver.Second(input.getContent());
        
        System.out.println(result);
        Assert.assertEquals("hhvsdkatysmiqjxunezgwcdpr", result);
    }
    
}
