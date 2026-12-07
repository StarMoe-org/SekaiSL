package com.resekai.sololive;

import android.app.Activity;
import android.app.Fragment;
import android.content.ContentResolver;
import android.content.ContentValues;
import android.content.Context;
import android.content.Intent;
import android.database.Cursor;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.provider.MediaStore;
import android.provider.OpenableColumns;
import android.view.Display;
import android.view.WindowManager;

import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;

/**
 * SekaiSL's files on Android, where an app cannot open a folder for the user: exported charts are copied
 * into the shared Download folder (MediaStore, Android 10+), imports come in through the system picker.
 */
public final class SLAndroidFiles {
    /** The picker's answer: null while it is open, "" when cancelled, the copied file's path, or "!" + an error. */
    private static String picked;

    private SLAndroidFiles() {
    }

    /**
     * Copies a file into a shared folder such as "Download/SekaiSL";
     * returns that folder + the name, or null before Android 10, where it needs a storage permission.
     */
    public static String publish(Context context, String path, String folder, String mime) throws IOException {
        Uri uri = insert(context, path, folder, mime);
        return uri == null ? null : folder + "/" + new File(path).getName();
    }

    /**
     * SekaiSL 120 帧: the display mode for a live at hz frames a second, the slowest of the current size whose rate is a whole
     * multiple of hz (on any other rate the game's FramerateUtility falls back to 60). With apply, asks the window for it
     * (preferredDisplayModeId; hz 0 gives the choice back to the system). Returns that mode's rate, 0 when there is none.
     */
    public static float refreshRate(final Activity activity, float hz, boolean apply) {
        Display display = activity.getWindowManager().getDefaultDisplay();
        Display.Mode now = display.getMode();
        Display.Mode pick = null;
        if (hz > 0f) {
            for (Display.Mode m : display.getSupportedModes()) {
                if (m.getPhysicalWidth() != now.getPhysicalWidth() || m.getPhysicalHeight() != now.getPhysicalHeight()) continue;
                float k = m.getRefreshRate() / hz;
                if (k < 0.99f || Math.abs(k - Math.round(k)) > 0.01f) continue;
                if (pick == null || m.getRefreshRate() < pick.getRefreshRate()) pick = m;
            }
        }
        if (apply) {
            final int id = pick != null ? pick.getModeId() : 0;
            activity.runOnUiThread(new Runnable() {
                @Override
                public void run() {
                    WindowManager.LayoutParams p = activity.getWindow().getAttributes();
                    if (p.preferredDisplayModeId == id) return;
                    p.preferredDisplayModeId = id;
                    activity.getWindow().setAttributes(p);
                }
            });
        }
        return pick != null ? pick.getRefreshRate() : 0f;
    }

    /** Like publish, then opens the system share sheet with the published file (a picture to send to a chat, say). */
    public static String share(Activity activity, String path, String folder, String mime, String title) throws IOException {
        Uri uri = insert(activity, path, folder, mime);
        if (uri == null) return null;
        Intent send = new Intent(Intent.ACTION_SEND);
        send.setType(mime);
        send.putExtra(Intent.EXTRA_STREAM, uri);
        send.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
        Intent chooser = Intent.createChooser(send, title);
        chooser.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
        activity.startActivity(chooser);
        return folder + "/" + new File(path).getName();
    }

    /** Copies the file into the shared folder through MediaStore; null before Android 10. */
    private static Uri insert(Context context, String path, String folder, String mime) throws IOException {
        if (Build.VERSION.SDK_INT < 29) return null;
        File source = new File(path);
        ContentValues values = new ContentValues();
        values.put(MediaStore.MediaColumns.DISPLAY_NAME, source.getName());
        values.put(MediaStore.MediaColumns.MIME_TYPE, mime);
        values.put(MediaStore.MediaColumns.RELATIVE_PATH, folder);
        values.put(MediaStore.MediaColumns.IS_PENDING, 1);
        ContentResolver resolver = context.getContentResolver();
        Uri collection = mime.startsWith("image/") ? MediaStore.Images.Media.EXTERNAL_CONTENT_URI : MediaStore.Downloads.EXTERNAL_CONTENT_URI;
        Uri uri = resolver.insert(collection, values);
        if (uri == null) throw new IOException("MediaStore insert failed");
        try (InputStream in = new FileInputStream(source); OutputStream out = resolver.openOutputStream(uri)) {
            if (out == null) throw new IOException("MediaStore open failed");
            copy(in, out);
        } catch (IOException e) {
            resolver.delete(uri, null, null);
            throw e;
        }
        values.clear();
        values.put(MediaStore.MediaColumns.IS_PENDING, 0);
        resolver.update(uri, values, null, null);
        return uri;
    }

    /** Opens the system file picker; the chosen file is copied into folder. Poll takePicked() for the answer. */
    public static void pick(final Activity activity, final String folder) {
        setPicked(null);
        activity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                PickFragment fragment = new PickFragment();
                Bundle args = new Bundle();
                args.putString("folder", folder);
                fragment.setArguments(args);
                activity.getFragmentManager().beginTransaction().add(fragment, "sekaisl-pick").commitAllowingStateLoss();
            }
        });
    }

    /** The picker's answer once (see picked); null while there is none. */
    public static synchronized String takePicked() {
        String answer = picked;
        picked = null;
        return answer;
    }

    private static synchronized void setPicked(String answer) {
        picked = answer;
    }

    /** Asks for the file and receives the answer; Unity's activity has no result hook of its own. */
    public static final class PickFragment extends Fragment {
        private static final int REQUEST = 0x5ec;

        @Override
        public void onCreate(Bundle state) {
            super.onCreate(state);
            if (state != null) return; // recreated with the activity: the picker was already asked
            Intent intent = new Intent(Intent.ACTION_OPEN_DOCUMENT);
            intent.addCategory(Intent.CATEGORY_OPENABLE);
            intent.setType("*/*");
            try {
                startActivityForResult(intent, REQUEST);
            } catch (Exception e) {
                finish("!" + e.getMessage());
            }
        }

        @Override
        public void onActivityResult(int request, int result, Intent data) {
            if (request != REQUEST) return;
            if (result != Activity.RESULT_OK || data == null || data.getData() == null) {
                finish("");
                return;
            }
            try {
                finish(copyIn(getActivity(), data.getData(), getArguments().getString("folder")));
            } catch (Exception e) {
                finish("!" + e.getMessage());
            }
        }

        private void finish(String answer) {
            setPicked(answer);
            getFragmentManager().beginTransaction().remove(this).commitAllowingStateLoss();
        }
    }

    private static String copyIn(Context context, Uri uri, String folder) throws IOException {
        File target = new File(folder, displayName(context, uri));
        target.getParentFile().mkdirs();
        try (InputStream in = context.getContentResolver().openInputStream(uri); OutputStream out = new FileOutputStream(target)) {
            if (in == null) throw new IOException("cannot read " + uri);
            copy(in, out);
        }
        return target.getAbsolutePath();
    }

    private static String displayName(Context context, Uri uri) {
        String name = null;
        try (Cursor cursor = context.getContentResolver().query(uri, new String[] { OpenableColumns.DISPLAY_NAME }, null, null, null)) {
            if (cursor != null && cursor.moveToFirst()) name = cursor.getString(0);
        } catch (Exception ignored) {
            // some providers answer no query; the fallback name below does
        }
        if (name != null) name = name.replace('/', '_').replace('\\', '_');
        if (name == null || name.isEmpty() || name.equals(".") || name.equals("..")) name = "import_" + System.currentTimeMillis();
        return name;
    }

    private static void copy(InputStream in, OutputStream out) throws IOException {
        byte[] buffer = new byte[64 * 1024];
        int n;
        while ((n = in.read(buffer)) > 0) out.write(buffer, 0, n);
    }
}
