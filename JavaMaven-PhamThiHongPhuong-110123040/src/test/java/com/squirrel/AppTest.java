package com.squirrel;

import org.junit.Test;
import static org.junit.Assert.*;

public class AppTest {

    @Test
    public void testPhuongTrinhCoMotNghiem() {
        App app = new App();

        String ketQua = app.PhuongTrinhBac1(2, 4);

        assertEquals("Nghiem x = -2.0", ketQua);
    }

    @Test
    public void testPhuongTrinhVoSoNghiem() {
        App app = new App();

        String ketQua = app.PhuongTrinhBac1(0, 0);

        assertEquals("Vo so nghiem", ketQua);
    }

    @Test
    public void testPhuongTrinhVoNghiem() {
        App app = new App();

        String ketQua = app.PhuongTrinhBac1(0, 5);

        assertEquals("Vo nghiem", ketQua);
    }
}