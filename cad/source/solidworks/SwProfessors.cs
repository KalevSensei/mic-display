// Mic Stand Audio Display · SolidWorks helper: Eino's native arm assembly with our clamp and display on it, for presenting.
// Authors: Kalev Soininen, Eino Laakso
// LAB University of Applied Sciences · Engineering Curiosity · 2026
// SPDX-License-Identifier: MIT
// Engineering notes: docs/ENGINEERING.md
//
// Builds cad/solidworks/MD_on_Eino_arm.SLDASM: Eino's A00 SLDASM as an unchanged sub-assembly at the origin, plus our
// A10-A12 clamp, hardware, D03 and the W00 board case placed with the matrices md_arm_showcase.py computed in A00's frame
// (cad/assembly/showcase/placements.json). Only the new top assembly and our own part copies are ever saved.
using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

public static class SwProfessors
{
    static void Log(string s) { Console.WriteLine(s); }
    public static string[] PFiles; public static double[][] PM; public static double[] Glass; public static string FaceImage; public static bool UseRaw = false; public static int MapType = 0;

    static double[] SwXf(double[] m)
    {
        return new double[] { m[0], m[4], m[8], m[1], m[5], m[9], m[2], m[6], m[10], m[3] / 1000.0, m[7] / 1000.0, m[11] / 1000.0, 1.0, 0, 0, 0 };
    }
    static double[] Xf(Component2 c) { return (double[])((MathTransform)c.Transform2).ArrayData; }
    static Component2[] Top(AssemblyDoc a)
    {
        var o = (object[])a.GetComponents(true); var l = new List<Component2>();
        if (o != null) foreach (var c in o) l.Add((Component2)c); return l.ToArray();
    }

    static void Look(Component2 c, double[] rgb, bool gloss)
    {
        // r g b ambient diffuse specular shininess transparency emission
        var mp = new double[] { rgb[0], rgb[1], rgb[2], 0.6, 0.8, gloss ? 1.0 : 0.25, gloss ? 0.95 : 0.25, 0.0, 0.0 };
        c.SetMaterialPropertyValues2(mp, (int)swInConfigurationOpts_e.swAllConfiguration, null);
    }

    static void Colour(AssemblyDoc asm)
    {
        foreach (var c in Top(asm))
        {
            string u = c.Name2.ToUpperInvariant();
            if (u.StartsWith("A00")) continue;                                  // Eino's arm keeps his own appearances
            if (u.StartsWith("W00")) Look(c, new[] { 0.015, 0.015, 0.02 }, true);   // board case + glass: black glossy
            else if (u.StartsWith("M4") || u.StartsWith("M5")) Look(c, new[] { 0.25, 0.26, 0.28 }, true); // steel
            else Look(c, new[] { 0.07, 0.07, 0.075 }, false);                   // printed parts: black PETG
        }
    }

    static void ProfessorsView(ModelDoc2 d, AssemblyDoc asm, double[] eye)
    {
        // camera looking from 'eye' direction (A00 frame) towards the model, then zoom to fit and save as a named view
        d.ShowNamedView2("*Front", (int)swStandardViews_e.swFrontView);
        var mv = (ModelView)d.ActiveView;
        var mu = (MathUtility)((SldWorks)Marshal.GetActiveObject("SldWorks.Application")).GetMathUtility();
        // build an orientation whose z axis (towards the viewer) is 'eye', with world +Y as up where possible
        double[] z = Norm(eye); double[] up = { 0, 1, 0 };
        double[] x = Norm(Cross(up, z)); double[] y = Cross(z, x);
        var arr = new double[] { x[0], y[0], z[0], x[1], y[1], z[1], x[2], y[2], z[2], 0, 0, 0, 1, 0, 0, 0 };
        mv.Orientation3 = (MathTransform)mu.CreateTransform(arr);
        d.ViewZoomtofit2();
        d.GraphicsRedraw2();
    }
    static double[] Cross(double[] a, double[] b) { return new[] { a[1]*b[2]-a[2]*b[1], a[2]*b[0]-a[0]*b[2], a[0]*b[1]-a[1]*b[0] }; }
    static double[] Norm(double[] a) { double n = Math.Sqrt(a[0]*a[0]+a[1]*a[1]+a[2]*a[2]); return new[] { a[0]/n, a[1]/n, a[2]/n }; }

    static void Picture(ModelDoc2 d, string path)
    {
        int e = 0, w = 0;
        bool ok = d.Extension.SaveAs3(path, 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent | (int)swSaveAsOptions_e.swSaveAsOptions_Copy, null, null, ref e, ref w);
        Log("picture " + path + " ok=" + ok + " e=" + e);
    }

    public static void Run(string mode, string a00, string outDir, double[] eye)
    {
        var sw = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
        Log("SW " + sw.RevisionNumber() + " pid " + sw.GetProcessID());
        string outAsm = Path.Combine(outDir, "MD_on_Eino_arm.SLDASM");
        string pdir = Path.Combine(outDir, "parts");
        ModelDoc2 d; AssemblyDoc asm;
        if (mode == "close")   // closes only our own assembly, then removes it so build starts clean
        {
            if (sw.GetOpenDocumentByName(outAsm) != null) sw.CloseDoc(outAsm);
            var docs = (object[])sw.GetDocuments();
            if (docs != null) foreach (ModelDoc2 od in docs) Log("open: " + od.GetPathName() + " visible=" + od.Visible);
            return;
        }
        if (mode == "build")
        {
            int err = 0, wrn = 0;
            string tpl = sw.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swDefaultTemplateAssembly);
            d = (ModelDoc2)sw.NewDocument(tpl, 0, 0, 0);
            asm = (AssemblyDoc)d;
            // our parts must be open (in memory) for AddComponents3
            var opened = new List<string>();
            foreach (var f in new HashSet<string>(PFiles))
            {
                var pd = (ModelDoc2)sw.OpenDoc6(Path.Combine(pdir, f + ".SLDPRT"), (int)swDocumentTypes_e.swDocPART, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref err, ref wrn);
                if (pd != null) opened.Add(pd.GetTitle()); else Log("could not open " + f + " err=" + err);
            }
            // Eino's assembly: already open in the session (read-only use), else opened silently
            if (sw.GetOpenDocumentByName(a00) == null)
                sw.OpenDoc6(a00, (int)swDocumentTypes_e.swDocASSEMBLY, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref err, ref wrn);
            var names = new List<string> { a00 };
            var xf = new List<double> { 1,0,0, 0,1,0, 0,0,1, 0,0,0, 1, 0,0,0 };
            for (int i = 0; i < PFiles.Length; i++) { names.Add(Path.Combine(pdir, PFiles[i] + ".SLDPRT")); xf.AddRange(SwXf(PM[i])); }
            var comps = (object[])asm.AddComponents3(names.ToArray(), xf.ToArray(), null);
            Log("added " + (comps == null ? 0 : comps.Length) + " components");
            d.ClearSelection2(true);
            foreach (Component2 c in comps) c.Select4(true, null, false);
            asm.FixComponent();
            d.ClearSelection2(true);
            sw.ActivateDoc3(d.GetTitle(), false, 0, ref err);
            foreach (var t in opened) sw.CloseDoc(t);
            Colour(asm);
            d.ForceRebuild3(false);
            // only the new top assembly is written (no SaveReferenced flag)
            bool ok = d.Extension.SaveAs3(outAsm, 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref err, ref wrn);
            Log("saved " + outAsm + " ok=" + ok + " e=" + err + " w=" + wrn);
        }
        else
        {
            d = (ModelDoc2)sw.GetOpenDocumentByName(outAsm);
            int err = 0, wrn = 0;
            if (d == null) d = sw.OpenDoc6(outAsm, (int)swDocumentTypes_e.swDocASSEMBLY, 0, "", ref err, ref wrn);
            sw.ActivateDoc3(d.GetTitle(), false, 0, ref err);
            asm = (AssemblyDoc)d;
        }
        // frame check: Eino's upper bar inside the sub-assembly vs the placement frame of md_arm_showcase.py
        foreach (var c in Top(asm))
        {
            if (!c.Name2.StartsWith("A00")) continue;
            foreach (Component2 ch in (object[])c.GetChildren())
            {
                var t = Xf(ch);
                Log("  arm " + ch.Name2 + " T(mm)=" + (t[9]*1000).ToString("F2") + "," + (t[10]*1000).ToString("F2") + "," + (t[11]*1000).ToString("F2"));
            }
        }
        if (mode == "build" || mode == "views")
        {
            sw.FrameState = (int)swWindowState_e.swWindowMaximized;
            ((ModelView)d.ActiveView).FrameState = (int)swWindowState_e.swWindowMaximized;
            Colour(asm);
            // close-up of the display on the clamp
            d.ClearSelection2(true);
            ProfessorsView(d, asm, eye);
            foreach (var c in Top(asm)) if (!c.Name2.StartsWith("A00")) c.Select4(true, null, false);
            d.ViewZoomToSelection();
            d.ClearSelection2(true);
            d.DeleteNamedView("Display close-up");
            d.NameView("Display close-up");
            Picture(d, Path.Combine(outDir, "display_closeup.png"));
            // whole arm
            ProfessorsView(d, asm, eye);
            d.DeleteNamedView("Professors");
            d.NameView("Professors");
            int e2 = 0, w2 = 0;
            d.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref e2, ref w2);
            Log("saved views e=" + e2 + " w=" + w2);
            d.ShowNamedView2("Professors", -1);
            d.GraphicsRedraw2();
            System.Threading.Thread.Sleep(1500);
            Picture(d, Path.Combine(outDir, "professors_view.png"));
        }
        if (mode == "decal")   // the live display face (docs/previews/settings/f1_live.png) on the glass of W00
        {
            Component2 w = null; foreach (var c in Top(asm)) if (c.Name2.StartsWith("W00")) w = c;
            var t = Xf(w); object junk;
            Face2 best = null; double bestScore = -1;
            foreach (Body2 b in (object[])w.GetBodies3((int)swBodyType_e.swSolidBody, out junk))
                foreach (Face2 f in (object[])b.GetFaces())
                {
                    var s = (Surface)f.GetSurface(); if (!s.IsPlane()) continue;
                    var n = (double[])f.Normal; double a = f.GetArea();
                    var wn = new[] { n[0]*t[0] + n[1]*t[3] + n[2]*t[6], n[0]*t[1] + n[1]*t[4] + n[2]*t[7], n[0]*t[2] + n[1]*t[5] + n[2]*t[8] };
                    double dot = wn[0]*Glass[0] + wn[1]*Glass[1] + wn[2]*Glass[2];
                    double rdot = n[0]*Glass[0] + n[1]*Glass[1] + n[2]*Glass[2];
                    if (a > 2e-4) Log("  plane area " + (a*1e6).ToString("F0") + " n=" + n[0].ToString("F3") + "," + n[1].ToString("F3") + "," + n[2].ToString("F3") + " dotT=" + dot.ToString("F3") + " dotRaw=" + rdot.ToString("F3") + " box=" + string.Join(",", Array.ConvertAll((double[])f.GetBox(), x => (x*1000).ToString("F1"))));
                    if (UseRaw) dot = rdot;
                    if (dot > 0.98 && a > bestScore) { best = f; bestScore = a; }
                }
            if (best == null) { Log("no glass face found"); return; }
            double dia = 2 * Math.Sqrt(bestScore / Math.PI);
            Log("glass face area " + (bestScore*1e6).ToString("F0") + " mm2, equivalent diameter " + (dia*1000).ToString("F1") + " mm");
            d.Extension.DeleteAllDecals();
            var dec = d.Extension.CreateDecal();
            var rm = (RenderMaterial)dec;
            rm.TextureFilename = FaceImage; rm.FileName = FaceImage; rm.MappingType = MapType; rm.FitWidth = false; rm.FitHeight = false; rm.XPosition = 0; rm.YPosition = 0;
            rm.FixedAspectRatio = true;
            rm.Width = dia; rm.Height = dia;
            bool ae = rm.AddEntity(best);
            int id = 0; bool ok = d.Extension.AddDecal(dec, out id);
            Log("decal entity=" + ae + " added=" + ok + " id=" + id);
            d.GraphicsRedraw2();
            int e3 = 0, w3 = 0; d.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref e3, ref w3);
        }
        if (mode == "decal" || mode == "views" || mode.StartsWith("show:"))
        {
            Log("decals in doc: " + d.Extension.GetDecalsCount() + ", display decals was " + d.Extension.GetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDecals, 0));
            d.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDecals, 0, true);
            sw.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDecals, true);
            d.GraphicsRedraw2();
        }
        if (mode.StartsWith("show:")) { d.ShowNamedView2(mode.Substring(5), -1); d.GraphicsRedraw2(); }
        if (mode == "list")
            foreach (var c in Top(asm)) { var b = (double[])c.GetBox(false, false); Log(c.Name2 + " box " + (b == null ? "-" : string.Join(",", Array.ConvertAll(b, x => (x*1000).ToString("F1"))))); }
    }
}
