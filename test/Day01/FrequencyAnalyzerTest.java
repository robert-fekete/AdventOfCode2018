/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package Day01;

import Util.FileResource;
import java.io.IOException;
import java.util.stream.Stream;
import org.junit.Assert;
import org.junit.Test;
import org.junit.Rule;

/**
 *
 * @author Roberto
 */
public class FrequencyAnalyzerTest {
    
    @Rule
    public FileResource input = new FileResource("/Day01/input.txt");
    
    @Test
    public void testFirstExample() throws IOException {
        
        var solver = new Solver();
        var result = solver.First(new String[]{"+1", "-2", "+3", "+1"});
        
        Assert.assertEquals(3, result);
    }
    
    @Test
    public void testFirstExample2() throws IOException {
        
        var solver = new Solver();
        var result = solver.First(new String[]{"+1", "+1", "-2"});
        
        Assert.assertEquals(0, result);
    }  
    
    @Test
    public void testFirstExample3() throws IOException {
        
        var solver = new Solver();
        var result = solver.First(new String[]{"+1", "+1", "+1"});
        
        Assert.assertEquals(3, result);
    }    
    
    @Test
    public void testFirstExample4() throws IOException {
        
        var solver = new Solver();
        var result = solver.First(new String[]{"-1", "-2", "-3"});
        
        Assert.assertEquals(-6, result);
    }    
    
    @Test
    public void testFirstInput() throws IOException {
        
        var solver = new Solver();
        var result = solver.First(input.getContent());
        
        System.out.println(result);
        Assert.assertEquals(590, result);
    }  
    @Test
    public void testSecondExample() throws IOException {
        
        var solver = new Solver();
        var result = solver.Second(new String[]{"+1", "-2", "+3", "+1"});
        
        Assert.assertEquals(2, result);
    }
    
    @Test
    public void testSecondExample2() throws IOException {
        
        var solver = new Solver();
        var result = solver.Second(new String[]{"+1", "-1"});
        
        Assert.assertEquals(0, result);
    }  
    
    @Test
    public void testSecondExample3() throws IOException {
        
        var solver = new Solver();
        var result = solver.Second(new String[]{"+3", "+3", "+4", "-2", "-4"});
        
        Assert.assertEquals(10, result);
    }    
    
    @Test
    public void testSecondExample4() throws IOException {
        
        var solver = new Solver();
        var result = solver.Second("-6, +3, +8, +5, -6".split(", "));
        
        Assert.assertEquals(5, result);
    }    
    
    @Test
    public void testSecondExample5() throws IOException {
        
        var solver = new Solver();
        var result = solver.Second("+7, +7, -2, -7, -4".split(", "));
        
        Assert.assertEquals(14, result);
    }    
    
    @Test
    public void testSecondInput() throws IOException {
        
        var solver = new Solver();
        var result = solver.Second(input.getContent());
        
        System.out.println(result);
        //Assert.assertEquals(590, result);
    }  
}
